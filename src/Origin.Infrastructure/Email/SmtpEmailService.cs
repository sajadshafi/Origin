using MailKit.Net.Smtp;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Origin.SharedKernel.Abstractions;

namespace Origin.Infrastructure.Email;

public class SmtpEmailService(
    IOptions<EmailSettings> emailSettings,
    ILogger<SmtpEmailService> logger) : IEmailService
{
    private readonly EmailSettings _emailSettings = emailSettings.Value;

    public async Task SendEmailAsync(
        string to,
        string subject,
        string body,
        bool isHtml = true,
        CancellationToken cancellationToken = default)
    {
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_emailSettings.SenderName, _emailSettings.SenderEmail));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;

        var bodyBuilder = new BodyBuilder
        {
            HtmlBody = isHtml ? body : null,
            TextBody = !isHtml ? body : null
        };
        message.Body = bodyBuilder.ToMessageBody();

        if (string.IsNullOrWhiteSpace(_emailSettings.SmtpHost))
        {
            logger.LogWarning(
                "SMTP Host is not configured. Email logged to console: To: {To}, Subject: {Subject}, Body: {Body}",
                to,
                subject,
                body);
            return;
        }

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(
                _emailSettings.SmtpHost,
                _emailSettings.SmtpPort,
                _emailSettings.EnableSsl ? MailKit.Security.SecureSocketOptions.StartTls : MailKit.Security.SecureSocketOptions.None,
                cancellationToken);

            if (!string.IsNullOrWhiteSpace(_emailSettings.SmtpUser))
            {
                await client.AuthenticateAsync(_emailSettings.SmtpUser, _emailSettings.SmtpPass, cancellationToken);
            }

            await client.SendAsync(message, cancellationToken);
            await client.DisconnectAsync(true, cancellationToken);

            logger.LogInformation("Email sent successfully to {To} with subject {Subject}", to, subject);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send email to {To} via SMTP", to);
            throw;
        }
    }
}
