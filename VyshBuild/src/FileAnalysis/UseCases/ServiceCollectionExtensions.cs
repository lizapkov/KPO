using FileAnalysis.UseCases.Analysis;
using FileAnalysis.UseCases.Analysis.Rules;
using FileAnalysis.UseCases.Reports.AnalyzeSubmission;
using FileAnalysis.UseCases.Reports.ListAssignmentReports;
using FileAnalysis.UseCases.Reports.ListSubmissionReports;
using Microsoft.Extensions.DependencyInjection;

namespace FileAnalysis.UseCases;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddUseCases(this IServiceCollection services)
    {

        services.AddSingleton<IBuildRule, NotEmptyRule>();
        services.AddSingleton<IBuildRule, ValidZipRule>();
        services.AddSingleton<IBuildRule, ProjectFileRule>();
        services.AddSingleton<IBuildRule, EntryPointRule>();
        services.AddSingleton<IBuildRule, NoEmptySourceFileRule>();

        services.AddSingleton<IBuildAnalyzer, BuildAnalyzer>();

        services.AddScoped<IAnalyzeSubmissionRequestHandler, AnalyzeSubmissionRequestHandler>();
        services.AddScoped<IListAssignmentReportsRequestHandler, ListAssignmentReportsRequestHandler>();
        services.AddScoped<IListSubmissionReportsRequestHandler, ListSubmissionReportsRequestHandler>();

        return services;
    }
}
