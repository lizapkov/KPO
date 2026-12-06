using System.Text.Json;
using FileAnalysis.Models;
using FileAnalysis.UseCases;

namespace FileAnalysis.Infrastructure.Json;

internal sealed class JsonBuildReportRepository : IBuildReportRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonBuildReportRepository(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "reports.json");
    }

    public async Task AddAsync(BuildReport report, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var all = await ReadAllAsync(ct);
            all.Add(BuildReportRecord.FromEntity(report));
            await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(all, JsonOptions), ct);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IReadOnlyList<BuildReport>> ListByAssignmentAsync(string assignmentId, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var all = await ReadAllAsync(ct);
            return all
                .Where(r => r.AssignmentId == assignmentId)
                .OrderBy(r => r.CreatedAtUtc)
                .Select(r => r.ToEntity())
                .ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<IReadOnlyList<BuildReport>> ListBySubmissionAsync(Guid submissionId, CancellationToken ct)
    {
        await _lock.WaitAsync(ct);
        try
        {
            var all = await ReadAllAsync(ct);
            return all
                .Where(r => r.SubmissionId == submissionId)
                .OrderBy(r => r.CreatedAtUtc)
                .Select(r => r.ToEntity())
                .ToList();
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<BuildReportRecord>> ReadAllAsync(CancellationToken ct)
    {
        if (!File.Exists(_filePath))
        {
            return new List<BuildReportRecord>();
        }

        var json = await File.ReadAllTextAsync(_filePath, ct);
        return JsonSerializer.Deserialize<List<BuildReportRecord>>(json) ?? new List<BuildReportRecord>();
    }
}
