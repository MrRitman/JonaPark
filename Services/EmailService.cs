using JonaPark.Models;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;

namespace JonaPark.Services
{
    public class EmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        public async Task EnviarCorreoReservaAsync(string destinatario, string asunto, string mensajeHtml)
        {
            var mail = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = asunto,
                Body = mensajeHtml,
                IsBodyHtml = true
            };

            mail.To.Add(destinatario);

            using var smtp = new SmtpClient(_settings.SmtpServer, _settings.Port)
            {
                Credentials = new NetworkCredential(_settings.SenderEmail, _settings.SenderPassword),
                EnableSsl = _settings.EnableSsl
            };

            try
            {
                await smtp.SendMailAsync(mail);
            }
            catch (Exception ex)
            {
                // Puedes usar logging, o simplemente para debug:
                throw new InvalidOperationException($"Error al enviar el correo: {ex.Message}", ex);
            }
        }
    }
}

