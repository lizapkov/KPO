using OrdersService.Models;

namespace OrdersService;

public interface IDataContext
{
    IQueryable<Order> Orders { get; }
    IQueryable<OutboxMessage> Outbox { get; }

    void Add<TEntity>(TEntity entity) where TEntity : class;
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
