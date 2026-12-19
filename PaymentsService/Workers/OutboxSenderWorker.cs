using Confluent.Kafka;
using Microsoft.EntityFrameworkCore;

namespace PaymentsService.Workers;

public class OutboxSenderWorker(
    IServiceScopeFactory scopeFactory,
    IConfiguration configuration,
    ILogger<OutboxSenderWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();

        var producerConfig = new ProducerConfig
        {
            BootstrapServers = configuration["Kafka:BootstrapServers"],
            Acks = Acks.All,
            EnableIdempotence = true
        };

        using var producer = new ProducerBuilder<string, string>(producerConfig).Build();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IDataContext>();

                var messages = await db.Outbox
                    .Where(m => m.SentAt == null)
                    .OrderBy(m => m.Id)
                    .Take(50)
                    .ToListAsync(stoppingToken);

                foreach (var message in messages)
                {
                    await producer.ProduceAsync(
                        message.Topic,
                        new Message<string, string> { Key = message.Key, Value = message.Payload },
                        stoppingToken);

                    message.SentAt = DateTime.UtcNow;
                    await db.SaveChangesAsync(stoppingToken);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Ошибка при отправке outbox в Kafka");
            }

            await Task.Delay(500, stoppingToken);
        }
    }
}
