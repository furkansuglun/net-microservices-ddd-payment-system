using PaymentService.Domain.ValueObjects;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Domain.Interfaces;



// 📌 FRAUD CHECK SERVICE INTERFACE — Domain'de tanımlanır
// SOLID-DIP: Domain, FraudCheck implementasyonunu bilmez
// Application katmanında FraudCheckChain implement eder
public interface IFraudCheckService
{
    Task<FraudResult> CheckAsync(CardNumber card, Money amount);
} 