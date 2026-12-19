using Microsoft.EntityFrameworkCore.Storage;
using PaymentsService.Models;

namespace PaymentsService;

public interface IDataContext
{
    IQueryable<Account> Accounts { get; }
    IQueryable<InboxMessage> Inbox { get; }
    IQueryable<OutboxMessage> Outbox { get; }

    void Add<TEntity>(TEntity entity) where TEntity : class;
    Task SaveChangesAsync(CancellationToken cancellationToken = default);

    Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);
}
