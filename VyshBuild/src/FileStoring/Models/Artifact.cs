namespace FileStoring.Models;

public sealed class Artifact
{
    public Guid Id { get; }
    public string FileName { get; }
    public long SizeBytes { get; }

    public Artifact(Guid id, string fileName, long sizeBytes){
        if (id == Guid.Empty){
            throw new ArgumentException("Artifact ID cannot be empty", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(fileName)){
            throw new ArgumentException("File name cannot be null or whitespace", nameof(fileName));
        }

        if (sizeBytes < 0){
            throw new ArgumentOutOfRangeException(nameof(sizeBytes), "Size cannot be negative");
        }

        Id = id;
        FileName = fileName.Trim();
        SizeBytes = sizeBytes;
    }
}
