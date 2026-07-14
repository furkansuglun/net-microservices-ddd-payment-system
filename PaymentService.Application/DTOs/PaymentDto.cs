using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Application.DTOs;

public record PaymentDto(
    Guid Id,
    decimal Amount,
    string Currency,
    string MaskedCardNumber,
    string Status,
    string MerchantId,
    DateTime CreatedAt,
    string? TransactionReference
);
