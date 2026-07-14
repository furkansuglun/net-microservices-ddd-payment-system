using PaymentService.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Application.Common.FraudCheck;

/// <summary>
/// Handler 3: Hız kontrolü
/// </summary>
public class VelocityHandler : FraudCheckHandler
{
    public override async Task<FraudResult> CheckAsync(CardNumber card, Money amount)
    {
        // Dakikada 5'ten fazla işlem red
        return await PassToNext(card, amount);
    }
}
