using Microsoft.EntityFrameworkCore;
using OrdersService.Models;

namespace OrdersService.Data;

internal sealed class OrdersDbContext(DbContextOptions<OrdersDbContext> options)
    : DbContext(options), IDataContext
{
    IQueryable<Order> IDataContext.Orders => Set<Order>();
    IQueryable<OutboxMessage> IDataContext.Outbox => Set<OutboxMessage>();

    void IDataContext.Add<TEntity>(TEntity entity) => Set<TEntity>().Add(entity);

    Task IDataContext.SaveChangesAsync(CancellationToken cancellationToken) =>
        base.SaveChangesAsync(cancellationToken);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(builder =>
        {
            builder.ToTable("orders");
            builder.HasKey(o => o.Id);
            builder.Property(o => o.Id).HasColumnName("id").ValueGeneratedNever();
            builder.Property(o => o.UserId).HasColumnName("user_id");
            builder.Property(o => o.Amount).HasColumnName("amount").HasPrecision(18, 2);
            builder.Property(o => o.Description).HasColumnName("description");
            builder.Property(o => o.Status).HasColumnName("status");
            builder.Property(o => o.CreatedAt).HasColumnName("created_at");
        });

        modelBuilder.Entity<OutboxMessage>(builder =>
        {
            builder.ToTable("outbox");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).HasColumnName("id");
            builder.Property(m => m.Topic).HasColumnName("topic");
            builder.Property(m => m.Key).HasColumnName("key");
            builder.Property(m => m.Payload).HasColumnName("payload");
            builder.Property(m => m.CreatedAt).HasColumnName("created_at");
            builder.Property(m => m.SentAt).HasColumnName("sent_at");
        });
    }
}
