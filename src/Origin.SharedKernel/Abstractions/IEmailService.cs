namespace Origin.SharedKernel.Abstractions;

public interface IEmailService
{
    public Task SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);
}
