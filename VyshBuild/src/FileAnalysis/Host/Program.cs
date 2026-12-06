using FileAnalysis.Infrastructure;
using FileAnalysis.Presentation.Endpoints;
using FileAnalysis.UseCases;

var builder = WebApplication.CreateBuilder(args);

var dataDirectory = builder.Configuration["Storage:DataDirectory"] ?? "data";
var fileStoringUrl = builder.Configuration["Services:FileStoring"] ?? "http://localhost:5101";

builder.Services.AddOpenApi();
builder.Services.AddUseCases();
builder.Services.AddInfrastructure(dataDirectory, fileStoringUrl);

var app = builder.Build();

app.MapOpenApi();
app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "File Analysis Service"));

app.MapReportsEndpoints();

app.Run();
