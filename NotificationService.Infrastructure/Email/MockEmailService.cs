using Microsoft.Extensions.Logging;
using NotificationService.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace NotificationService.Infrastructure.Email;

/// <summary>
/// // 📌 MOCK EMAIL SERVICE
// Gerçekte SendGrid, AWS SES, SMTP kullanılır
// Şimdilik log'a yazıyoruz
// SOLID-OCP: Gerçek servise geçmek için sadece bu class değişir
/// </summary>
public class MockEmailService: IEmailService
{
    private readonly ILogger<MockEmailService> _logger;

    public MockEmailService(ILogger<MockEmailService> logger)
        => _logger = logger;

    public Task SendAsync(
      string to, string subject, string body,
      CancellationToken ct = default)
    {
        _logger.LogInformation(
            "[EMAIL MOCK] To: {To} | Subject: {Subject} | Body: {Body}",
            to, subject, body);

        // Gerçek implementasyon:
        // return _sendGridClient.SendEmailAsync(...);

        return Task.CompletedTask;
    }

}
