using FileAnalysis.Models;
using FileAnalysis.UseCases.Analysis;

namespace FileAnalysis.UseCases.Reports.AnalyzeSubmission;

internal sealed class AnalyzeSubmissionRequestHandler(
    IFileStoringClient fileStoring,
    IArtifactInspector inspector,
    IBuildAnalyzer analyzer,
    IBuildReportRepository reports) : IAnalyzeSubmissionRequestHandler
{
    public async Task<BuildReportDto?> HandleAsync(AnalyzeSubmissionRequest request, CancellationToken ct)
    {
        await using var content = await fileStoring.DownloadArtifactAsync(request.SubmissionId, ct);
        if (content is null)
        {
            return null;
        }



        var inspected = await inspector.InspectAsync(content, ct);
        var checks = analyzer.Analyze(inspected);


        var report = new BuildReport(
            Guid.NewGuid(),
            request.SubmissionId,
            request.AssignmentId,
            request.Student,
            DateTime.UtcNow,
            checks);

        await reports.AddAsync(report, ct);

        return report.ToDto();
    }
}
