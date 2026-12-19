namespace OrdersService.Models;

public class Order
{
    public Guid Id { get; set; }
    public long UserId { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = "";
    public string Status { get; set; } = OrderStatus.New;
    public DateTime CreatedAt { get; set; }
}

public static class OrderStatus
{
    public const string New = "NEW";
    public const string Finished = "FINISHED";
    public const string Cancelled = "CANCELLED";
}
