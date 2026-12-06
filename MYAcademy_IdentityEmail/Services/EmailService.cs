using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using MimeKit.Utils;

namespace MYAcademy_IdentityEmail.Services
{
    public class EmailService : IEmailService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _config;

        public EmailService(IWebHostEnvironment env, IConfiguration config)
        {
            _env = env;
            _config = config;
        }
        public async Task SendActivationMailAsync(string toEmail, string fullName, int code)
        {
            var s = _config.GetSection("MailSettings");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(s["DisplayName"], s["From"]));
            message.To.Add(new MailboxAddress(fullName, toEmail));
            message.Subject = "Ozgurnurivural.com - Hesap Aktivasyonu";

            var builder = new BodyBuilder();

            var logoPath = Path.Combine(_env.WebRootPath, "images", "logo-onv-koyu-zemin.png");
            var logo = builder.LinkedResources.Add(logoPath);
            logo.ContentId = MimeUtils.GenerateMessageId();

            var templatePath = Path.Combine(_env.WebRootPath, "EmailTemplates", "Activation.html");
            var html = await File.ReadAllTextAsync(templatePath);
            html = html.Replace("{{LogoCid}}", logo.ContentId)
                       .Replace("{{FullName}}", System.Net.WebUtility.HtmlEncode(fullName))
                       .Replace("{{Code}}", code.ToString())
                       .Replace("{{Year}}", DateTime.Now.Year.ToString());

            builder.HtmlBody = html;
            builder.TextBody = $"Merhaba {fullName}, doğrulama kodunuz: {code}";

            message.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(s["Host"], int.Parse(s["Port"]!), SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(s["From"], s["Password"]);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }
        public async Task SendPasswordResetMailAsync(string toEmail, string fullName, String ResetLink)
        {
            var s = _config.GetSection("MailSettings");

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(s["DisplayName"], s["From"]));
            message.To.Add(new MailboxAddress(fullName, toEmail));
            message.Subject = "Ozgurnurivural.com - Şifre Sıfırlama";

            var builder = new BodyBuilder();

            var logoPath = Path.Combine(_env.WebRootPath, "images", "logo-onv-koyu-zemin.png");
            var logo = builder.LinkedResources.Add(logoPath);
            logo.ContentId = MimeUtils.GenerateMessageId();

            var templatePath = Path.Combine(_env.WebRootPath, "EmailTemplates", "PasswordReset.html");
            var html = await File.ReadAllTextAsync(templatePath);
            html = html.Replace("{{LogoCid}}", logo.ContentId)
                       .Replace("{{FullName}}", System.Net.WebUtility.HtmlEncode(fullName))
                       .Replace("{{ResetLink}}", ResetLink.ToString())
                       .Replace("{{Year}}", DateTime.Now.Year.ToString());

            builder.HtmlBody = html;
            builder.TextBody = $"Merhaba {fullName}, şifre Sıfırlama Linki: {ResetLink}";

            message.Body = builder.ToMessageBody();

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync(s["Host"], int.Parse(s["Port"]!), SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync(s["From"], s["Password"]);
            await smtp.SendAsync(message);
            await smtp.DisconnectAsync(true);
        }

       
    }
}