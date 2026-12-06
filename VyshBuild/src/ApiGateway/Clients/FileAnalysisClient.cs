using System.Net.Http.Json;
using ApiGateway.Models;

namespace ApiGateway.Clients;

internal sealed class FileAnalysisClient(HttpClient http)
{
    public async Task<BuildReportResponse> AnalyzeAsync(SubmissionResponse submission, CancellationToken ct)
    {
        var request = new
        {
            submissionId = submission.SubmissionId,
            assignmentId = submission.AssignmentId,
            student = submission.Student
        };

        using var response = await http.PostAsJsonAsync("/reports/analyze", request, ct);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<BuildReportResponse>(ct))!;
    }

    public async Task<AssignmentReportsResponse> ListByAssignmentAsync(string assignmentId, CancellationToken ct)
    {
        var url = $"/assignments/{Uri.EscapeDataString(assignmentId)}/reports";

        using var response = await http.GetAsync(url, ct);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<AssignmentReportsResponse>(ct))!;
    }

    public async Task<SubmissionReportsResponse> ListBySubmissionAsync(Guid submissionId, CancellationToken ct)
    {
        using var response = await http.GetAsync($"/submissions/{submissionId}/reports", ct);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<SubmissionReportsResponse>(ct))!;
    }
}
