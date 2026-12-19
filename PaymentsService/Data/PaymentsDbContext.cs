using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using PaymentsService.Models;

namespace PaymentsService.Data;

internal sealed class PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
    : DbContext(options), IDataContext
{
    IQueryable<Account> IDataContext.Accounts => Set<Account>();
    IQueryable<InboxMessage> IDataContext.Inbox => Set<InboxMessage>();
    IQueryable<OutboxMessage> IDataContext.Outbox => Set<OutboxMessage>();

    void IDataContext.Add<TEntity>(TEntity entity) => Set<TEntity>().Add(entity);

    Task IDataContext.SaveChangesAsync(CancellationToken cancellationToken) =>
        base.SaveChangesAsync(cancellationToken);

    Task<IDbContextTransaction> IDataContext.BeginTransactionAsync(CancellationToken cancellationToken) =>
        Database.BeginTransactionAsync(cancellationToken);

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Account>(builder =>
        {
            builder.ToTable("accounts");
            builder.HasKey(a => a.UserId);
            builder.Property(a => a.UserId).HasColumnName("user_id").ValueGeneratedNever();
            builder.Property(a => a.Balance).HasColumnName("balance").HasPrecision(18, 2);
        });

        modelBuilder.Entity<InboxMessage>(builder =>
        {
            builder.ToTable("inbox");
            builder.HasKey(m => m.Id);
            builder.Property(m => m.Id).HasColumnName("id");
            builder.Property(m => m.MessageId).HasColumnName("message_id");
            builder.Property(m => m.Payload).HasColumnName("payload");
            builder.Property(m => m.ReceivedAt).HasColumnName("received_at");
            builder.Property(m => m.ProcessedAt).HasColumnName("processed_at");

            builder.HasIndex(m => m.MessageId).IsUnique();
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
