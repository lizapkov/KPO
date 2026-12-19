namespace OrdersService.Messages;

public record PaymentResult(Guid OrderId, bool Success, string Reason);
