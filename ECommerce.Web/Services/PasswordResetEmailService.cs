using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Web.Services;

public class PasswordResetEmailService
{
    private readonly IConfiguration _configuration;

    public PasswordResetEmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendAsync(
        string recipientEmail,
        string resetLink)
    {
        // SMTP ayarlarını configuration üzerinden al
        var host = _configuration["Email:SmtpHost"];
        var port = _configuration.GetValue<int>("Email:SmtpPort", 587);
        var username = _configuration["Email:Username"];
        var password = _configuration["Email:Password"];
        var fromAddress = _configuration["Email:FromAddress"];

        // Eksik ayar kontrolü
        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password) ||
            string.IsNullOrWhiteSpace(fromAddress))
        {
            throw new InvalidOperationException(
                "SMTP e-posta ayarları eksik.");
        }

        // E-posta mesajını oluştur
        using var message = new MailMessage
        {
            From = new MailAddress(fromAddress),
            Subject = "E-Ticaret - Şifre Sıfırlama",
            Body =
                "Merhaba,\n\n" +
                "Şifrenizi sıfırlamak için aşağıdaki bağlantıyı kullanın:\n\n" +
                resetLink + "\n\n" +
                "Bağlantı 30 dakika geçerlidir.\n\n" +
                "Bu işlemi siz talep etmediyseniz " +
                "e-postayı dikkate almayabilirsiniz.",
            IsBodyHtml = false
        };

        message.To.Add(recipientEmail);

        // SMTP istemcisini oluştur
        using var smtpClient = new SmtpClient(host, port)
        {
            Credentials = new NetworkCredential(
                username,
                password
            ),
            EnableSsl = true
        };

        // E-postayı gönder
        await smtpClient.SendMailAsync(message);
    }
}
