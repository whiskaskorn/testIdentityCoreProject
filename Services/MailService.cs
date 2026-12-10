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
    string? _text { get; set; }
    string? _subject { get; set; }
    public MyMailService(IConfiguration configuration)
    {
        _developerUsername = configuration["DeveloperDatas:Username"];
        _developerEmail = configuration["DeveloperDatas:Email"];
        _PasswordForMailKit = configuration["DeveloperDatas:PasswordForMailKit"];
    }
    public async Task MessageEmail(int num,string userUsername,string userEmail, string confirmLink)
    {
        if(num == 1)
        {
            _text = $"Для завершення реєстрації перейдіть за посиланням: \n{confirmLink}";
            _subject = $"Підтвердження електронної пошти";
        }
        if(num == 2)
        {
             _text = $"Для скидання паролю вставте токен в тіло запиту за шляхом: /reset-password \n{confirmLink}";
             _subject = $"Скидання паролю";
        }
        var message = new MimeMessage();
        message.From.Add(new MailboxAddress(_developerUsername, _developerEmail!));
        message.To.Add(new MailboxAddress(userUsername,userEmail));
        message.Subject = _subject!;
        message.Body = new TextPart("plain")
        {
            Text = _text!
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