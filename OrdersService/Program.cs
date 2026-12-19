using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrdersService;
using OrdersService.Data;
using OrdersService.Models;
using System.Text.Json;
using OrdersService.Messages;
using OrdersService.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi("api");
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IDataContext>(sp => sp.GetRequiredService<OrdersDbContext>());
builder.Services.AddHostedService<MigrationRunner>();
builder.Services.AddHostedService<OutboxSenderWorker>();
builder.Services.AddHostedService<PaymentResultConsumerWorker>();

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/api.json", "Orders API"));

app.MapPost("/orders", async (
    [FromHeader(Name = "X-User-Id")] long userId,
    CreateOrderBody body,
    IDataContext db) =>
{
    if (body.Amount <= 0)
    {
        return Results.BadRequest(new { error = "Amount must be positive" });
    }

    var order = new Order
    {
        Id = Guid.NewGuid(),
        UserId = userId,
        Amount = body.Amount,
        Description = body.Description ?? "",
        Status = OrderStatus.New,
        CreatedAt = DateTime.UtcNow
    };

    var paymentRequest = new PaymentRequest(order.Id, userId, body.Amount);

    var outboxMessage = new OutboxMessage
    {
        Topic = "payment-requests",
        Key = order.Id.ToString(),
        Payload = JsonSerializer.Serialize(paymentRequest),
        CreatedAt = DateTime.UtcNow
    };

    db.Add(order);
    db.Add(outboxMessage);
    await db.SaveChangesAsync();

    return Results.Ok(order);
});

app.MapGet("/orders", async (
    [FromHeader(Name = "X-User-Id")] long userId,
    IDataContext db) =>
{
    var orders = await db.Orders
        .Where(o => o.UserId == userId)
        .OrderBy(o => o.CreatedAt)
        .ToListAsync();

    return Results.Ok(orders);
});

app.MapGet("/orders/{id:guid}", async (
    Guid id,
    [FromHeader(Name = "X-User-Id")] long userId,
    IDataContext db) =>
{
    var order = await db.Orders.SingleOrDefaultAsync(o => o.Id == id && o.UserId == userId);

    if (order == null)
    {
        return Results.NotFound(new { error = "Order not found" });
    }

    return Results.Ok(order);
});

app.Run();
public record CreateOrderBody(decimal Amount, string? Description);
