using System.Text.Json;
using FileStoring.Models;
using FileStoring.UseCases;

namespace FileStoring.Infrastructure.Json;

internal sealed class JsonSubmissionRepository : ISubmissionRepository
{
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true};

    private readonly string _filePath;
    private readonly SemaphoreSlim _lock = new(1, 1);

    public JsonSubmissionRepository(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "submissions.json");

    }

    public async Task AddAsync(Submission submission, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            var all = await ReadAllAsync(cancellationToken);
            all.Add(SubmissionRecord.FromEntity(submission));
            await File.WriteAllTextAsync(_filePath, JsonSerializer.Serialize(all, JsonOptions), cancellationToken);
        }
        finally
        {
            _lock.Release();
        }
    }

    public async Task<Submission?> GetAsync(Guid id, CancellationToken cancellationToken)
    {
        await _lock.WaitAsync(cancellationToken);
        try
        {
            var all = await ReadAllAsync(cancellationToken);
            return all.FirstOrDefault(r => r.Id == id)?.ToEntity();
        }
        finally
        {
            _lock.Release();
        }
    }

    private async Task<List<SubmissionRecord>> ReadAllAsync(CancellationToken cancellationToken)
    {
        if (!File.Exists(_filePath)){
            return new List<SubmissionRecord>();
        }

        var json = await File.ReadAllTextAsync(_filePath, cancellationToken);
        return JsonSerializer.Deserialize<List<SubmissionRecord>>(json) ?? new List<SubmissionRecord>();
    }


}
