using System.Net;
using System.Net.Http.Json;
using ApiGateway.Models;

namespace ApiGateway.Clients;

internal sealed class FileStoringClient(HttpClient http)
{
    public async Task<SubmissionResponse> UploadAsync(
        string student,
        string assignmentId,
        string fileName,
        Stream content,
        CancellationToken ct)
    {
        using var form = new MultipartFormDataContent();
        form.Add(new StringContent(student), "student");
        form.Add(new StringContent(assignmentId), "assignmentId");
        form.Add(new StreamContent(content), "file", fileName);

        using var response = await http.PostAsync("/submissions", form, ct);

        if (response.StatusCode == HttpStatusCode.BadRequest)
        {
            throw new ArgumentException(await response.Content.ReadAsStringAsync(ct));
        }

        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<SubmissionResponse>(ct))!;
    }

    public async Task<SubmissionResponse?> GetSubmissionAsync(Guid submissionId, CancellationToken ct)
    {
        using var response = await http.GetAsync($"/submissions/{submissionId}", ct);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<SubmissionResponse>(ct);
    }
}
