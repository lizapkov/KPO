using System.Text.Json;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using OrdersService.Messages;
using OrdersService.Models;

namespace OrdersService.Workers;

public class PaymentResultConsumerWorker(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<PaymentResultConsumerWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"],
            GroupId = "orders-service",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe("payment-results");

        while (!stoppingToken.IsCancellationRequested)
        {
            ConsumeResult<string, string>? result = null;

            try
            {

                result = consumer.Consume(stoppingToken);

                var payment = JsonSerializer.Deserialize<PaymentResult>(result.Message.Value)!;
                var newStatus = payment.Success ? OrderStatus.Finished : OrderStatus.Cancelled;

                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IDataContext>();

                await db.Orders
                    .Where(o => o.Id == payment.OrderId && o.Status == OrderStatus.New)
                    .ExecuteUpdateAsync(s => s.SetProperty(o => o.Status, newStatus), stoppingToken);

                consumer.Commit(result);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при получении результата оплаты");

                if (result != null)
                {
                    consumer.Seek(result.TopicPartitionOffset);
                }

                await Task.Delay(2000, stoppingToken);
            }
        }

        consumer.Close();
    }
}
