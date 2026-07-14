using PaymentService.Domain.Interfaces;
using PaymentService.Domain.ValueObjects;

namespace PaymentService.Application.Common.FraudCheck;

/// <summary>
/// 📌 FACADE — zinciri dışarıya tek interface ile sunar
/// </summary>
public class FraudCheckService : IFraudCheckService
{
    private readonly FraudCheckHandler _chain;

    public FraudCheckService(BlacklistHandler blacklist,LimitHandler limit,VelocityHandler velocity)
    {
        blacklist.SetNext(limit).SetNext(velocity);
        _chain = blacklist;
    }

    public Task<FraudResult> CheckAsync(CardNumber card, Money amount)
    {
        return _chain.CheckAsync(card, amount);
    }
}
