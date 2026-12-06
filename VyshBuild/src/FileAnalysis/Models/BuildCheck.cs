namespace FileAnalysis.Models;

public sealed class BuildCheck
{
    public string Name { get; }
    public bool IsRequired { get;}
    public bool Passed { get;}
    public string Message { get; }

    public BuildCheck(string name, bool isRequired, bool passed, string message)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Check name cannot be empty", nameof(name));

        if (string.IsNullOrWhiteSpace(message))
            throw new ArgumentException("Check message cannot be empty", nameof(message));

        Name = name.Trim();
        IsRequired = isRequired;
        Passed = passed;
        Message = message.Trim();
    }
}
