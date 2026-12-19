namespace PaymentsService.Models;

public class InboxMessage
{
    public long Id { get; set; }
    public Guid MessageId { get; set; }
    public string Payload { get; set; } = "";
    public DateTime ReceivedAt { get; set; }
    public DateTime? ProcessedAt { get; set; }
}
