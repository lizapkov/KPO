namespace FileAnalysis.UseCases.Reports;

public sealed record BuildCheckDto(string Name, bool Passed, string Message);
