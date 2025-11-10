using MailKit.Net.Smtp;
using MimeKit;

namespace NotificationService.Services;

public class EmailService
{
    private readonly IConfiguration _config;

    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var emailConfig = _config.GetSection("Email");

        var message = new MimeMessage();
        message.From.Add(MailboxAddress.Parse(emailConfig["FromEmail"]));
        message.To.Add(MailboxAddress.Parse(to));
        message.Subject = subject;
        message.Body = new TextPart("plain") { Text = body };

        using var client = new SmtpClient();
        try
        {
            await client.ConnectAsync(emailConfig["SmtpHost"], int.Parse(emailConfig["SmtpPort"]), false);
            await client.AuthenticateAsync(emailConfig["Username"], emailConfig["Password"]);
            await client.SendAsync(message);
            Console.WriteLine($"[Email] Sent to {to}: {subject}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[Email Error] {ex.Message}");
        }
        finally
        {
            await client.DisconnectAsync(true);
        }
    }
}