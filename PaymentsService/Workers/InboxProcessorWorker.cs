using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using PaymentsService.Messages;
using PaymentsService.Models;

namespace PaymentsService.Workers;

public class InboxProcessorWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<InboxProcessorWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var db = scope.ServiceProvider.GetRequiredService<IDataContext>();

                var messages = await db.Inbox
                    .Where(m => m.ProcessedAt == null)
                    .OrderBy(m => m.Id)
                    .Take(20)
                    .ToListAsync(stoppingToken);

                foreach (var message in messages)
                {
                    await ProcessMessage(db, message, stoppingToken);
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Ошибка при обработке inbox");
            }

            await Task.Delay(500, stoppingToken);
        }
    }

    private static async Task ProcessMessage(IDataContext db, InboxMessage message, CancellationToken ct)
    {
        var request = JsonSerializer.Deserialize<PaymentRequest>(message.Payload)!;

        await using var transaction = await db.BeginTransactionAsync(ct);

        var claimedRows = await db.Inbox
            .Where(m => m.Id == message.Id && m.ProcessedAt == null)
            .ExecuteUpdateAsync(s => s.SetProperty(m => m.ProcessedAt, DateTime.UtcNow), ct);

        if (claimedRows == 0)
        {
            return;
        }

        var changedRows = await db.Accounts
            .Where(a => a.UserId == request.UserId && a.Balance >= request.Amount)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.Balance, a => a.Balance - request.Amount), ct);

        PaymentResult result;

        if (changedRows == 1)
        {
            result = new PaymentResult(request.OrderId, true, "Paid");
        }
        else
        {
            var accountExists = await db.Accounts.AnyAsync(a => a.UserId == request.UserId, ct);
            var reason = accountExists ? "Not enough money" : "Account not found";
            result = new PaymentResult(request.OrderId, false, reason);
        }

        db.Add(new OutboxMessage
        {
            Topic = "payment-results",
            Key = request.OrderId.ToString(),
            Payload = JsonSerializer.Serialize(result),
            CreatedAt = DateTime.UtcNow
        });

        await db.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }
}
