using MediatR;
using PaymentService.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace PaymentService.Application.Queries;

/// <summary>
/// 📌 QUERY — sadece okur, hiçbir şey değiştirmez
/// </summary>
public record GetPaymentQuery(Guid PaymentId) : IRequest<PaymentDto>;

