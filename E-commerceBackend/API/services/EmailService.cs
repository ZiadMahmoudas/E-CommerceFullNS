

using API.services.interfaceService;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;


public class EmailService : IEmailService
{
    private readonly IConfiguration _config;
    public EmailService(IConfiguration config)
    {
        _config = config;
    }

    public async Task SendEmailAsync(string to, string subject, string body)
    {
        var email = new MimeMessage();
        email.From.Add(MailboxAddress.Parse(_config["GmailSmtp:UserName"]));
        email.To.Add(MailboxAddress.Parse(to));
        email.Subject = subject;

        var builder = new BodyBuilder { HtmlBody = body };
        email.Body = builder.ToMessageBody();

        using var smtp = new SmtpClient();
        await smtp.ConnectAsync(_config["GmailSmtp:Host"], int.Parse(_config["GmailSmtp:Port"]), SecureSocketOptions.StartTls);
        await smtp.AuthenticateAsync(_config["GmailSmtp:UserName"], _config["GmailSmtp:Password"]);
        await smtp.SendAsync(email);
        await smtp.DisconnectAsync(true);
    }
}
