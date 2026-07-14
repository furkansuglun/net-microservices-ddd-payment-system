namespace NotificationService.Domain.Interfaces;

/// <summary>
/// // 📌 EMAIL SERVICE INTERFACE
// Gerçekte SendGrid, AWS SES gibi bir servis kullanılır
/// </summary>
public interface IEmailService
{
    Task SendAsync(
        string to, string subject, string body,
        CancellationToken ct = default);
}
