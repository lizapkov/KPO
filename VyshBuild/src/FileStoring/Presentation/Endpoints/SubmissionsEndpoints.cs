using FileStoring.UseCases.Submissions.DownloadArtifact;
using FileStoring.UseCases.Submissions.GetSubmission;
using FileStoring.UseCases.Submissions.UploadSubmission;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;

namespace FileStoring.Presentation.Endpoints;

public static class SubmissionsEndpoints
{
    public static WebApplication MapSubmissionsEndpoints(this WebApplication app)
    {
        app.MapGroup("/submissions")
            .WithTags("Submissions")
            .MapUploadSubmission()
            .MapGetSubmission()
            .MapDownloadArtifact();

        return app;
    }

    private static RouteGroupBuilder MapUploadSubmission(this RouteGroupBuilder group)
    {
        group.MapPost("", async (
                [FromForm] string student,
                [FromForm] string assignmentId,
                IFormFile file,
                IUploadSubmissionRequestHandler handler,
                CancellationToken ct) =>
            {
                try
                {
                    await using var stream = file.OpenReadStream();

                    var request = new UploadSubmissionRequest(
                        student,
                        assignmentId,
                        Path.GetFileName(file.FileName),
                        file.Length,
                        stream);

                    var response = await handler.HandleAsync(request, ct);

                    return Results.Created($"/submissions/{response.SubmissionId}", response);
                }
                catch (ArgumentException ex)
                {
                    return Results.BadRequest(new { error = ex.Message });
                }
            })
            .DisableAntiforgery()
            .WithName("UploadSubmission")
            .WithSummary("Upload a submission")
            .WithDescription("Saves the file and registers a new submission (student, assignment, file)");

        return group;
    }

    private static RouteGroupBuilder MapGetSubmission(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}", async (Guid id, IGetSubmissionRequestHandler handler, CancellationToken ct) =>
            {
                var response = await handler.HandleAsync(new GetSubmissionRequest(id), ct);

                return response is null
                    ? Results.NotFound(new { error = $"Submission {id} not found" })
                    : Results.Ok(response);
            })
            .WithName("GetSubmission")
            .WithSummary("Get a submission by ID");

        return group;
    }

    private static RouteGroupBuilder MapDownloadArtifact(this RouteGroupBuilder group)
    {
        group.MapGet("/{id:guid}/artifact", async (Guid id, IDownloadArtifactRequestHandler handler, CancellationToken ct) =>
            {
                var response = await handler.HandleAsync(new DownloadArtifactRequest(id), ct);

                return response is null
                    ? Results.NotFound(new { error = $"Artifact of submission {id} not found" })
                    : Results.File(response.Content, "application/octet-stream", response.FileName);
            })
            .WithName("DownloadArtifact")
            .WithSummary("Download the file of a submission");

        return group;
    }

}
