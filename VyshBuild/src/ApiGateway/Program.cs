using ApiGateway.Clients;
using ApiGateway.Endpoints;

var builder = WebApplication.CreateBuilder(args);

var fileStoringUrl = builder.Configuration["Services:FileStoring"] ?? "http://localhost:5101";
var fileAnalysisUrl = builder.Configuration["Services:FileAnalysis"] ?? "http://localhost:5102";

builder.Services.AddOpenApi();

builder.Services.AddHttpClient<FileStoringClient>(client =>
{
    client.BaseAddress = new Uri(fileStoringUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});

builder.Services.AddHttpClient<FileAnalysisClient>(client =>
{
    client.BaseAddress = new Uri(fileAnalysisUrl);
    client.Timeout = TimeSpan.FromSeconds(15);
});

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "API Gateway"));

app.MapGatewayEndpoints();

app.Run();
