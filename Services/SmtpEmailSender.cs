using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace WebBanHang.Services;

// Gửi email xác nhận đăng ký qua SMTP. Nếu chưa cấu hình Smtp:Host thì ghi nội dung email ra log (chỉ dùng khi phát triển).
public class SmtpEmailSender(
    IConfiguration configuration,
    IHostEnvironment environment,
    ILogger<SmtpEmailSender> logger) : IEmailSender
{
    public async Task SendEmailAsync(string email, string subject, string htmlMessage)
    {
        var smtp = configuration.GetSection("Smtp");
        var host = smtp["Host"];

        if (string.IsNullOrWhiteSpace(host))
        {
            // Nội dung email chứa mã bí mật nên chỉ ghi ra log khi phát triển.
            if (environment.IsDevelopment())
                logger.LogWarning("Chưa cấu hình Smtp. Email tới {Email} | {Subject}: {Body}", email, subject, htmlMessage);
            else
                logger.LogError("Chưa cấu hình Smtp nên không gửi được email '{Subject}'.", subject);
            return;
        }

        var username = smtp["Username"] ?? string.Empty;
        var from = string.IsNullOrWhiteSpace(smtp["FromEmail"]) ? username : smtp["FromEmail"]!;

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(smtp["FromName"] ?? "WebBanHang", from));
        message.To.Add(MailboxAddress.Parse(email));
        message.Subject = subject;
        message.Body = new TextPart("html") { Text = htmlMessage };

        using var client = new SmtpClient();
        await client.ConnectAsync(host, int.Parse(smtp["Port"] ?? "587"), SecureSocketOptions.StartTls);
        await client.AuthenticateAsync(username, smtp["Password"] ?? string.Empty);
        await client.SendAsync(message);
        await client.DisconnectAsync(true);
    }
}
