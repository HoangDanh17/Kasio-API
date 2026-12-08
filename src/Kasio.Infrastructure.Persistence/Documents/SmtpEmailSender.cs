using System.Net;
using System.Net.Mail;
using Kasio.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Kasio.Infrastructure.Persistence.Documents;

public sealed class SmtpEmailSender(
    IOptions<SmtpOptions> options,
    ILogger<SmtpEmailSender> logger) : IEmailSender
{
    public async Task SendAsync(
        string to, string subject, string htmlBody, CancellationToken cancellationToken = default)
    {
        var smtp = options.Value;

        if (string.IsNullOrWhiteSpace(smtp.Host))
        {
            logger.LogWarning(
                "SMTP chưa cấu hình. Email tới {To}, subject {Subject}: {Body}",
                to, subject, htmlBody);
            return;
        }

        using var client = new SmtpClient(smtp.Host, smtp.Port)
        {
            EnableSsl = smtp.EnableSsl
        };

        if (!string.IsNullOrWhiteSpace(smtp.UserName))
            client.Credentials = new NetworkCredential(smtp.UserName, smtp.Password);

        using var message = new MailMessage(smtp.From, to, subject, htmlBody)
        {
            IsBodyHtml = true
        };

        await client.SendMailAsync(message, cancellationToken);

        logger.LogInformation(
            "Đã gửi email tới {To} với tiêu đề {Subject}.", to, subject);
    }
}
