using PaymentService.Domain.ValueObjects;

namespace PaymentService.Application.Common.FraudCheck;

/// <summary>
/// Handler 2: Tutar limiti
/// </summary>
public class LimitHandler : FraudCheckHandler
{
    public override async Task<FraudResult> CheckAsync(CardNumber card, Money amount)
    {
        if (amount.Amount > 50_000)
            return FraudResult.Denied("Tek işlem limiti aşıldı");
        return await PassToNext(card, amount); 
    }
}
