using ISEA.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace ISEA.Infrastructure.Services;

public class EmailService : IEmailService
{
    private readonly ILogger<EmailService> _logger;

    public EmailService(ILogger<EmailService> logger)
    {
        _logger = logger;
    }

    public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        // TODO: Implement actual email sending (e.g., using SendGrid, SMTP, etc.)
        _logger.LogInformation("Email sent to {To} with subject: {Subject}", to, subject);
        await Task.CompletedTask;
    }

    public async Task SendEmailAsync(IEnumerable<string> to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        foreach (var email in to)
        {
            await SendEmailAsync(email, subject, body, isHtml, cancellationToken);
        }
    }

    public async Task SendTemplateEmailAsync(string to, string templateName, object model, CancellationToken cancellationToken = default)
    {
        // TODO: Implement template-based email sending
        _logger.LogInformation("Template email {Template} sent to {To}", templateName, to);
        await Task.CompletedTask;
    }
}
