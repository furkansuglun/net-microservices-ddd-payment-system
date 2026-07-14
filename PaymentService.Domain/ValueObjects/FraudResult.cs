using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Domain.ValueObjects;

// 📌 FRAUD RESULT — sonuç nesnesi
// Record kullandık çünkü sadece veri taşıyor
public record FraudResult(bool IsAllowed, string? Reason)
{
    public static FraudResult Allowed()
        => new(true, null);

    public static FraudResult Denied(string reason)
        => new(false, reason);
}
