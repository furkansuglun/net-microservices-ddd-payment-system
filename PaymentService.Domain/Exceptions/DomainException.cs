namespace PaymentService.Domain.Exceptions;


// 📌 DOMAIN EXCEPTION — iş kuralı ihlali
// Global middleware bu tipi 400 Bad Request'e çevirir
public class DomainException : Exception
{
    public DomainException(string message) : base(message) { }
}

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message) { }
}

public class PaymentFraudException : Exception
{
    public PaymentFraudException(string reason) : base(reason) { }
}

