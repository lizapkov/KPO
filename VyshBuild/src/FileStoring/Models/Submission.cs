namespace FileStoring.Models;

public sealed class Submission
{
    public Guid Id { get; }
    public string Student { get; }
    public string AssignmentId { get; }
    public DateTime SubmittedAtUtc { get; }
    public Artifact Artifact { get; }

    public Submission(Guid id, string student, string assignmentId, DateTime submittedAtUtc, Artifact artifact){

        if (id == Guid.Empty){
            throw new ArgumentException("Submission ID cannot be empty", nameof(id));
        }

        if (string.IsNullOrWhiteSpace(student)){
            throw new ArgumentException("Student cannot be empty", nameof(student));
        }

        if (string.IsNullOrWhiteSpace(assignmentId)){
            throw new ArgumentException("Assignment ID cannot be empty", nameof(assignmentId));
        }

        Id = id;
        Student = student.Trim();
        AssignmentId = assignmentId.Trim();
        SubmittedAtUtc = submittedAtUtc;
        Artifact = artifact ?? throw new ArgumentNullException(nameof(artifact));
    }
}
