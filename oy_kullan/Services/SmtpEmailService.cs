using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

public class SmtpEmailService
{
    private readonly IConfiguration _configuration;

    public SmtpEmailService(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task SendEmailAsync(string toEmail, string subject, string body)
    {
        // EmailSettings kısmını al
        var smtpSettings = _configuration.GetSection("EmailSettings");
        var smtpHost = smtpSettings["SmtpServer"];
        var smtpPort = int.Parse(smtpSettings["SmtpPort"]);
        var smtpUser = smtpSettings["SenderEmail"];
        var smtpPassword = smtpSettings["SenderPassword"];
        var enableSsl = bool.Parse(smtpSettings["EnableSsl"]);

        // E-posta mesajını oluştur
        var mailMessage = new MailMessage
        {
            From = new MailAddress(smtpUser),
            Subject = subject,
            Body = body,
            IsBodyHtml = true
        };

        mailMessage.To.Add(toEmail);

        try
        {
            // SMTP istemcisi oluştur ve ayarla
            using var smtpClient = new SmtpClient(smtpHost, smtpPort)
            {
                Credentials = new NetworkCredential(smtpUser, smtpPassword),
                EnableSsl = enableSsl
            };

            // E-posta gönder
            await smtpClient.SendMailAsync(mailMessage);
        }
        catch (SmtpException ex)
        {
            Console.WriteLine($"SMTP hatası: {ex.Message}");
            throw;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"E-posta gönderim hatası: {ex.Message}");
            throw;
        }
    }
}
