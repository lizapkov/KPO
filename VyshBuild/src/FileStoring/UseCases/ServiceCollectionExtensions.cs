using FileStoring.UseCases.Submissions.DownloadArtifact;
using FileStoring.UseCases.Submissions.GetSubmission;
using FileStoring.UseCases.Submissions.UploadSubmission;
using Microsoft.Extensions.DependencyInjection;

namespace FileStoring.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {
        services.AddScoped<IUploadSubmissionRequestHandler, UploadSubmissionRequestHandler>();
        services.AddScoped<IGetSubmissionRequestHandler, GetSubmissionRequestHandler>();
        services.AddScoped<IDownloadArtifactRequestHandler, DownloadArtifactRequestHandler>();

        return services;
    }
}
