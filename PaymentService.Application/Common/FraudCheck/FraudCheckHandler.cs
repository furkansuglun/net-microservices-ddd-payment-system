using PaymentService.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Application.Common.FraudCheck;

/// <summary>
/// 📌 CHAIN OF RESPONSIBILITY PATTER
/// er handler kendi kontrolünü yapar, sonra zincire geçer
///  SOLID-OCP: Yeni kontrol = yeni class, mevcut kod değişmez
/// </summary>
public abstract class FraudCheckHandler
{
    protected FraudCheckHandler? _next;
    public FraudCheckHandler SetNext(FraudCheckHandler next)
    { 
        _next = next; 
        return next; 
    }

    public abstract Task<FraudResult> CheckAsync(CardNumber card, Money amount);
    protected Task<FraudResult> PassToNext(CardNumber card, Money amount)
        => _next != null 
        ? _next.CheckAsync(card, amount)
        : Task.FromResult(FraudResult.Allowed());

}
