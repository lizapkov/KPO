using System.Text.Json;
using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Messages;
using PaymentsService.Models;

namespace PaymentsService.Workers;

public class InboxReceiverWorker(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<InboxReceiverWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();

        var consumerConfig = new ConsumerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"],
            GroupId = "payments-service",
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = false
        };

        using var consumer = new ConsumerBuilder<string, string>(consumerConfig).Build();
        consumer.Subscribe("payment-requests");

        while (!stoppingToken.IsCancellationRequested)
        {
            ConsumeResult<string, string>? result = null;

            try
            {
                result = consumer.Consume(stoppingToken);

                var request = JsonSerializer.Deserialize<PaymentRequest>(result.Message.Value)!;

                await SaveToInbox(request, result.Message.Value, stoppingToken);
                consumer.Commit(result);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Ошибка при получении сообщения из Kafka");

                if (result != null)
                {
                    consumer.Seek(result.TopicPartitionOffset);
                }

                await Task.Delay(2000, stoppingToken);
            }
        }

        consumer.Close();
    }

    private async Task SaveToInbox(PaymentRequest request, string payload, CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<IDataContext>();
        var alreadyExists = await db.Inbox.AnyAsync(m => m.MessageId == request.OrderId, ct);
        if (alreadyExists)
        {
            return;
        }

        db.Add(new InboxMessage
        {
            MessageId = request.OrderId,
            Payload = payload,
            ReceivedAt = DateTime.UtcNow
        });

        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            using var checkScope = scopeFactory.CreateScope();
            var checkDb = checkScope.ServiceProvider.GetRequiredService<IDataContext>();
            var exists = await checkDb.Inbox.AnyAsync(m => m.MessageId == request.OrderId, ct);

            if (!exists)
            {
                throw;
            }
        }
    }
}
