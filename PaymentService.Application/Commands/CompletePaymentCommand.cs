using MediatR;

namespace PaymentService.Application.Commands;

public record CompletePaymentCommand(
    Guid PaymentId,
    string TransactionReference
) : IRequest<CompletePaymentResult>;

public record CompletePaymentResult(
    Guid PaymentId,
    string Status
); 
 