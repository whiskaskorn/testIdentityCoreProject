using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace testIdentity.Api.Services;

public class MyMailService
{
    string? _developerUsername { get; set; }
    string? _developerEmail { get; set; }
    string? _PasswordForMailKit { get; set; }
    public MyMailService(IConfiguration configuration)
    {
        _developerUsername = configuration["DeveloperDatas:Username"];
        _developerEmail = configuration["DeveloperDatas:Email"];
        _PasswordForMailKit = configuration["DeveloperDatas:PasswordForMailKit"];
    }
    public async Task MessageEmail(string userUsername,string userEmail, string confirmLink)
    {

        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_developerUsername, _developerEmail!));
        message.To.Add(new MailboxAddress(userUsername,userEmail));
        message.Subject = $"Підтвердження електронної пошти";
        message.Body = new TextPart("plain")
        {
            Text = @$"Для завершення реєстрації перейдіть за посиланням:\n{confirmLink}"
        };

        await SendMessageAsync(message);
    }
    private async Task SendMessageAsync(MimeMessage message)
    {

        using (var client = new SmtpClient())
        {
            await client.ConnectAsync("smtp.gmail.com",465,SecureSocketOptions.SslOnConnect);
            await client.AuthenticateAsync(_developerEmail!, _PasswordForMailKit!);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}