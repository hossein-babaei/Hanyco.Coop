using Microsoft.AspNetCore.Identity.UI.Services;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace Helpers
{
    public class EmailSender : IEmailSender
    {
        public async Task SendEmailAsync(string email, string subject, string message)
        {
            string userName = ConfigurationManager.AppSetting["Smtp:Username"];

            MailMessage mail = new MailMessage();
            using SmtpClient SmtpServer = new SmtpClient(ConfigurationManager.AppSetting["Smtp:Domain"]);
            SmtpServer.UseDefaultCredentials = false;
            mail.From = new MailAddress(userName, ConfigurationManager.AppSetting["Smtp:DisplayName"]);
            mail.To.Add(email);
            mail.Subject = subject;
            mail.Body = message;
            mail.IsBodyHtml = true;

            SmtpServer.Port = Convert.ToInt32(ConfigurationManager.AppSetting["Smtp:Port"]);
            SmtpServer.Credentials = new NetworkCredential(userName, ConfigurationManager.AppSetting["Smtp:Password"]);
            SmtpServer.EnableSsl = Convert.ToBoolean(ConfigurationManager.AppSetting["Smtp:EnableSsl"]);

            await SmtpServer.SendMailAsync(mail);
        }
    }
}
