using ApiGateway.Clients;
using ApiGateway.Models;
using Microsoft.AspNetCore.Mvc;

namespace ApiGateway.Endpoints;

public static class GatewayEndpoints
{
    public static WebApplication MapGatewayEndpoints(this WebApplication app)
    {
        app.MapGroup("/submissions")
            .WithTags("Submissions")
            .MapSubmit()
            .MapGetSubmission()
            .MapRetryAnalysis()
            .MapSubmissionReports()
            .MapSubmissionCard();

        app.MapGroup("/assignments")
            .WithTags("Assignments")
            .MapAssignmentReports()
            .MapAssignmentCard();

        return app;
    }

    private static RouteGroupBuilder MapSubmit(this RouteGroupBuilder group)
    {
        group.MapPost("", async (
                [FromForm] string student,
                [FromForm] string assignmentId,
                IFormFile file,
                FileStoringClient store,
                FileAnalysisClient analysis,
                CancellationToken ct) =>
            {
                SubmissionResponse submission;

                try
                {
                    await using var stream = file.OpenReadStream();
                    submission = await store.UploadAsync(
                        student, assignmentId, Path.GetFileName(file.FileName), stream, ct);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
                catch (Exception)
                {
                    return Unavailable("File Storing Service");
                }

                try
                {
                    var report = await analysis.AnalyzeAsync(submission, ct);
                    return Results.Ok(new SubmitResponse(submission, report, null));
                }
                catch (Exception)
                {
                    var warning = "Submission is saved, but File Analysis Service is unavailable. " +
                                  $"Retry later: POST /submissions/{submission.SubmissionId}/analyze";

                    return Results.Json(new SubmitResponse(submission, null, warning), statusCode: 202);
                }
            })
            .DisableAntiforgery()
            .WithName("Submit")
            .WithSummary("Submit a work: save the file, then analyze it");

        return group;
    }

    private static RouteGroupBuilder MapGetSubmission(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", async (Guid id, FileStoringClient store, CancellationToken ct) =>
            {
                try
                {
                    var submission = await store.GetSubmissionAsync(id, ct);

                    if (submission is null)
                    {
                        return Results.NotFound(new { error = $"Submission {id} not found" });
                    }

                    return Results.Ok(submission);
                }
                catch (Exception)
                {
                    return Unavailable("File Storing Service");
                }
            })
            .WithName("GetSubmission")
            .WithSummary("Get a submission by ID");

        return group;
    }

    private static RouteGroupBuilder MapRetryAnalysis(this RouteGroupBuilder group)
    {
        group.MapPost("/{id:guid}/analyze", async (
                Guid id,
                FileStoringClient store,
                FileAnalysisClient analysis,
                CancellationToken ct) =>
            {
                SubmissionResponse? submission;

                try
                {
                    submission = await store.GetSubmissionAsync(id, ct);
                }
                catch (Exception)
                {
                    return Unavailable("File Storing Service");
                }

                if (submission is null)
                {
                    return Results.NotFound(new { error = $"Submission {id} not found" });
                }

                try
                {
                    var report = await analysis.AnalyzeAsync(submission, ct);
                    return Results.Ok(report);
                }
                catch (Exception)
                {
                    return Unavailable("File Analysis Service");
                }
            })
            .WithName("RetryAnalysis")
            .WithSummary("Run the analysis of an already saved submission again");

        return group;
    }

    private static RouteGroupBuilder MapSubmissionReports(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}/reports", async (Guid id, FileAnalysisClient analysis, CancellationToken ct) =>
            {
                try
                {
                    var response = await analysis.ListBySubmissionAsync(id, ct);
                    return Results.Ok(response);
                }
                catch (Exception)
                {
                    return Unavailable("File Analysis Service");
                }
            })
            .WithName("GetSubmissionReports")
            .WithSummary("Build reports of one submission");

        return group;
    }

    private static RouteGroupBuilder MapAssignmentReports(this RouteGroupBuilder group)
    {
        group.MapGet("/{assignmentId}/reports", async (string assignmentId, FileAnalysisClient analysis, CancellationToken ct) =>
            {
                try
                {
                    var response = await analysis.ListByAssignmentAsync(assignmentId, ct);
                    return Results.Ok(response);
                }
                catch (Exception)
                {
                    return Unavailable("File Analysis Service");
                }
            })
            .WithName("GetAssignmentReports")
            .WithSummary("Summary and build reports of all submissions of an assignment");

        return group;
    }

    private static RouteGroupBuilder MapSubmissionCard(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}/card", async (Guid id, FileAnalysisClient analysis, CancellationToken ct) =>
            {
                try
                {
                    var response = await analysis.ListBySubmissionAsync(id, ct);
                    return Results.Text(BuildCardFormatter.FormatSubmission(response));
                }
                catch (Exception)
                {
                    return Unavailable("File Analysis Service");
                }
            })
            .WithName("GetSubmissionCard")
            .WithSummary("Build card of a submission");

        return group;
    }

    private static RouteGroupBuilder MapAssignmentCard(this RouteGroupBuilder group)
    {
        group.MapGet("/{assignmentId}/card", async (string assignmentId, FileAnalysisClient analysis, CancellationToken ct) =>
            {
                try
                {
                    var summary = await analysis.ListByAssignmentAsync(assignmentId, ct);
                    return Results.Text(BuildCardFormatter.FormatSummary(summary));
                }
                catch (Exception)
                {
                    return Unavailable("File Analysis Service");
                }
            })
            .WithName("GetAssignmentCard")
            .WithSummary("Summary of an assignment: who built and who did not");

        return group;
    }

    private static IResult Unavailable(string serviceName)
    {
        return Results.Json(
            new { error = $"{serviceName} is unavailable. Please try again later." },
            statusCode: 503);
    }
}
