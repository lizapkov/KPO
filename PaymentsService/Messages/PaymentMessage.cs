namespace PaymentsService.Messages;

public record PaymentRequest(Guid OrderId, long UserId, decimal Amount);

public record PaymentResult(Guid OrderId, bool Success, string Reason);
