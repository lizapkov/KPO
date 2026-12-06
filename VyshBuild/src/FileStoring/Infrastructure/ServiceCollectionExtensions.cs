using FileStoring.Infrastructure.Files;
using FileStoring.Infrastructure.Json;
using FileStoring.UseCases;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoring.Infrastructure;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string dataDirectory)
    {
        services.AddSingleton<ISubmissionRepository>(_ => new JsonSubmissionRepository(dataDirectory));
        services.AddSingleton<IArtifactStorage>(_ => new LocalArtifactStorage(dataDirectory));

        return services;
    }
}
