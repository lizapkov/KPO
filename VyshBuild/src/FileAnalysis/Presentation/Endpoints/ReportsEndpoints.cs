using FileAnalysis.UseCases.Reports.AnalyzeSubmission;
using FileAnalysis.UseCases.Reports.ListAssignmentReports;
using FileAnalysis.UseCases.Reports.ListSubmissionReports;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace FileAnalysis.Presentation.Endpoints;

public static class ReportsEndpoints
{
    public static WebApplication MapReportsEndpoints(this WebApplication app)
    {
        app.MapGroup("/reports")
            .WithTags("Reports")
            .MapAnalyze();

        app.MapGroup("/submissions")
            .WithTags("Reports")
            .MapSubmissionReports();

        app.MapGroup("/assignments")
            .WithTags("Reports")
            .MapAssignmentReports();

        return app;
    }

    private static RouteGroupBuilder MapAnalyze(this RouteGroupBuilder group)
    {
        group.MapPost("/analyze", async (
                AnalyzeSubmissionRequest request,
                IAnalyzeSubmissionRequestHandler handler,
                CancellationToken ct) =>
            {
                try
                {
                    var report = await handler.HandleAsync(request, ct);

                    if (report is null)
                    {
                        return Results.NotFound(new { error = $"File of submission {request.SubmissionId} was not found in File Storing Service" });
                    }

                    return Results.Ok(report);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
                catch (HttpRequestException)
                {
                    return Results.Json(new { error = "File Storing Service is unavailable" }, statusCode: 503);
                }
                catch (TaskCanceledException)
                {
                    return Results.Json(new { error = "File Storing Service did not respond in time" }, statusCode: 503);
                }
            })
            .WithName("AnalyzeSubmission")
            .WithSummary("Analyze a submission and save the build report");

        return group;
    }

    private static RouteGroupBuilder MapSubmissionReports(this RouteGroupBuilder group)
    {
        group.MapGet("/{submissionId:guid}/reports", async (
                Guid submissionId,
                IListSubmissionReportsRequestHandler handler,
                CancellationToken ct) =>
            {
                var response = await handler.HandleAsync(new ListSubmissionReportsRequest(submissionId), ct);
                return Results.Ok(response);
            })
            .WithName("ListSubmissionReports")
            .WithSummary("Build reports of one submission");

        return group;
    }

    private static RouteGroupBuilder MapAssignmentReports(this RouteGroupBuilder group)
    {
        group.MapGet("/{assignmentId}/reports", async (
                string assignmentId,
                IListAssignmentReportsRequestHandler handler,
                CancellationToken ct) =>
            {
                var response = await handler.HandleAsync(new ListAssignmentReportsRequest(assignmentId), ct);
                return Results.Ok(response);
            })
            .WithName("ListAssignmentReports")
            .WithSummary("Summary and build reports of all submissions of an assignment");

        return group;
    }
}
