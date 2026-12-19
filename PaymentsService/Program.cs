using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PaymentsService;
using PaymentsService.Data;
using PaymentsService.Models;
using PaymentsService.Workers;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi("api");
builder.Services.AddDbContext<PaymentsDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IDataContext>(sp => sp.GetRequiredService<PaymentsDbContext>());
builder.Services.AddHostedService<MigrationRunner>();
builder.Services.AddHostedService<InboxReceiverWorker>();
builder.Services.AddHostedService<InboxProcessorWorker>();
builder.Services.AddHostedService<OutboxSenderWorker>();

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/api.json", "Payments API"));


app.MapPost("/payments/accounts", async (
    [FromHeader(Name = "X-User-Id")] long userId,
    IDataContext db) =>
{
    var exists = await db.Accounts.AnyAsync(a => a.UserId == userId);
    if (exists)
    {
        return Results.Conflict(new { error = "Account already exists" });
    }

    db.Add(new Account { UserId = userId, Balance = 0 });

    try
    {
        await db.SaveChangesAsync();
    }
    catch (DbUpdateException)
    {
        return Results.Conflict(new { error = "Account already exists" });
    }

    return Results.Ok(new { userId, balance = 0m });
});

app.MapPost("/payments/accounts/deposit", async (
    [FromHeader(Name = "X-User-Id")] long userId,
    DepositBody body,
    IDataContext db) =>
{
    if (body.Amount <= 0)
    {
        return Results.BadRequest(new { error = "Amount must be positive" });
    }

    var changedRows = await db.Accounts
        .Where(a => a.UserId == userId)
        .ExecuteUpdateAsync(s => s.SetProperty(a => a.Balance, a => a.Balance + body.Amount));

    if (changedRows == 0)
    {
        return Results.NotFound(new { error = "Account not found" });
    }

    var balance = await db.Accounts
        .Where(a => a.UserId == userId)
        .Select(a => a.Balance)
        .SingleAsync();

    return Results.Ok(new { userId, balance });
});

app.MapGet("/payments/accounts/balance", async (
    [FromHeader(Name = "X-User-Id")] long userId,
    IDataContext db) =>
{
    var account = await db.Accounts.SingleOrDefaultAsync(a => a.UserId == userId);

    if (account == null)
    {
        return Results.NotFound(new { error = "Account not found" });
    }

    return Results.Ok(new { userId, balance = account.Balance });
});

app.Run();

public record DepositBody(decimal Amount);
