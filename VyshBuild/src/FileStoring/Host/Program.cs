using FileStoring.Infrastructure;
using FileStoring.Presentation.Endpoints;
using FileStoring.UseCases;

var builder = WebApplication.CreateBuilder(args);

var dataDirectory = builder.Configuration["Storage:DataDirectory"] ?? "data";

builder.Services.AddOpenApi();
builder.Services.AddUseCases();
builder.Services.AddInfrastructure(dataDirectory);

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "File Storing Service"));

app.MapSubmissionsEndpoints();

app.Run();
