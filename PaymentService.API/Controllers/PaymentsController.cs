using MediatR;
using Microsoft.AspNetCore.Mvc;
using PaymentService.Application.Commands;
using PaymentService.Application.DTOs;
using PaymentService.Application.Queries;

namespace PaymentService.API.Controllers;

/// <summary>
/// // 📌 CONTROLLER — ince tutulur
// SOLID-SRP: Sadece HTTP al, MediatR'a gönder, response dön
// İş mantığı YOKTUR — Domain halleder
// MEDIATOR PATTERN: Controller Handler'ı tanımaz

/// </summary>
[ApiController]
[Route("api/payments")]
public class PaymentsController : ControllerBase
{
    private readonly IMediator _mediator;
    public PaymentsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    public async Task<IActionResult> InitiatePayment(
        [FromBody] InitiatePaymentCommand cmd, CancellationToken ct)
    {
        var result = await _mediator.Send(cmd, ct);
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetPayment(Guid id, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new GetPaymentQuery(id), cancellationToken);
        return Ok(result);
    }

    [HttpPost("{id:guid}/complete")]
    public async Task<IActionResult> CompletePayment(Guid id, [FromBody] CompletePaymentRequest paymentResult, CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(new CompletePaymentCommand(id, paymentResult.TransactionReference), cancellationToken);
        return Ok(result);
    }
}
