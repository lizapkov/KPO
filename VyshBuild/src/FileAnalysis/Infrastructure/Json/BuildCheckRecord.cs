namespace FileAnalysis.Infrastructure.Json;

internal sealed record BuildCheckRecord(string Name, bool IsRequired, bool Passed, string Message);
