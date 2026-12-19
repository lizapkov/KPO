namespace OrdersService.Messages;

public record PaymentRequest(Guid OrderId, long UserId, decimal Amount);
