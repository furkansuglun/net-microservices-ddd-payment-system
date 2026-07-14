using PaymentService.Domain.ValueObjects;

namespace PaymentService.Application.Common.FraudCheck;

/// <summary>
/// Handler 1: Kara liste
/// </summary>
public class BlacklistHandler : FraudCheckHandler
{
    public override async Task<FraudResult> CheckAsync(CardNumber card, Money amount)
    {
        // Gerçekte DB'den kara liste kontrolü yapılır
        var isBlacklisted = false; // TODO: repo.IsBlacklistedAsync(card.Value)
        if (isBlacklisted)
            return FraudResult.Denied("Kart kara listede");
        return await PassToNext(card, amount);
    }
}
