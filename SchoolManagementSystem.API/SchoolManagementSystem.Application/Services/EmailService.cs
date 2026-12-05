using Microsoft.Extensions.Options;
using SchoolManagementSystem.Application.Interfaces;
using SchoolManagementSystem.Infrastructure.CommonUtilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Net;
using System.Runtime;

namespace SchoolManagementSystem.Application.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _emailSettings;
        public EmailService(IOptions<EmailSettings> emailSettings)
        {
            this._emailSettings = emailSettings.Value;
        }
        public async Task SendAsync(string toEmail, string subject, string body, bool isHtml = true)
        {
            var message = new MailMessage
            {
                From = new MailAddress(_emailSettings.SenderEmail, _emailSettings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = isHtml
            };

            message.To.Add(new MailAddress(toEmail));
            using var smtp = new SmtpClient(_emailSettings.SmtpServer, _emailSettings.SmtpPort)
            {
                EnableSsl = _emailSettings.UseSsl,
                Credentials = new NetworkCredential(
                _emailSettings.Username,
                _emailSettings.Password)
            };
            await smtp.SendMailAsync(message);
        }
    }
}
