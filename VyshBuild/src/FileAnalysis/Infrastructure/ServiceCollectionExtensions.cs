using FileAnalysis.Infrastructure.Archives;
using FileAnalysis.Infrastructure.Http;
using FileAnalysis.Infrastructure.Json;
using FileAnalysis.UseCases;
using FileAnalysis.UseCases.Analysis;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysis.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        string dataDirectory,
        string fileStoringBaseUrl)
    {
        services.AddSingleton<IArtifactInspector, ZipArtifactInspector>();
        services.AddSingleton<IBuildReportRepository>(_ => new JsonBuildReportRepository(dataDirectory));

        services.AddHttpClient<IFileStoringClient, HttpFileStoringClient>(client =>
        {
            client.BaseAddress = new Uri(fileStoringBaseUrl);
            client.Timeout = TimeSpan.FromSeconds(10);
        });

        return services;
    }
}
