using System.Net;
using FileAnalysis.UseCases;

namespace FileAnalysis.Infrastructure.Http;

internal sealed class HttpFileStoringClient(HttpClient http) : IFileStoringClient
{
    public async Task<Stream?> DownloadArtifactAsync(Guid submissionId, CancellationToken cancellationToken)
    {
        using var response = await http.GetAsync($"/submissions/{submissionId}/artifact", cancellationToken);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();

        var bytes = await response.Content.ReadAsByteArrayAsync(cancellationToken);
        return new MemoryStream(bytes);
    }
}
