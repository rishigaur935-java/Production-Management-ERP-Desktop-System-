using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Mail;

namespace lanloginpage
{
    public static class MailHelper
    {
        // Loaded from environment variables/appSettings by default. Never hardcode secrets here.
        public static string smtpHost = SecureAppConfig.SmtpHost;
        public static int smtpPort = SecureAppConfig.SmtpPort;
        public static string smtpUser = SecureAppConfig.SmtpEmail;
        public static string smtpPassword = SecureAppConfig.SmtpPassword;
        public static bool enableSsl = SecureAppConfig.SmtpEnableSsl;

        public static bool IsConfigured
        {
            get
            {
                return !string.IsNullOrWhiteSpace(smtpHost) &&
                       smtpPort > 0 &&
                       !string.IsNullOrWhiteSpace(smtpUser) &&
                       !string.IsNullOrWhiteSpace(smtpPassword);
            }
        }

        public static void SendBom(string receiverEmail, string projectName, string pdfPath)
        {
            if (!IsConfigured)
            {
                throw new InvalidOperationException("SMTP settings are not configured.");
            }

            if (!File.Exists(pdfPath))
            {
                throw new FileNotFoundException("The PDF attachment was not found.", pdfPath);
            }

            using (var message = new MailMessage())
            {
                message.From = new MailAddress(smtpUser, "LAN Technologies");
                message.Subject = "Mechanical BOM - " + projectName;
                message.Body =
                    "Please find attached the Mechanical Bill of Materials for project " +
                    projectName +
                    ".";
                message.IsBodyHtml = false;
                message.To.Add(new MailAddress(receiverEmail));
                message.Attachments.Add(new Attachment(pdfPath));

                using (var client = new SmtpClient(smtpHost, smtpPort))
                {
                    client.EnableSsl = enableSsl;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(smtpUser, smtpPassword);
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Timeout = 30000;
                    client.Send(message);
                }
            }
        }

        public static void SendFiles(
            string receiverEmail,
            string subject,
            string body,
            IEnumerable<string> attachmentPaths)
        {
            if (!IsConfigured)
            {
                throw new InvalidOperationException("SMTP settings are not configured.");
            }

            using (var message = new MailMessage())
            {
                message.From = new MailAddress(smtpUser, "LAN Technologies");
                message.Subject = subject;
                message.Body = body;
                message.IsBodyHtml = false;
                message.To.Add(new MailAddress(receiverEmail));

                foreach (var path in attachmentPaths)
                {
                    if (string.IsNullOrWhiteSpace(path) || !File.Exists(path))
                    {
                        throw new FileNotFoundException("The selected attachment was not found.", path);
                    }

                    message.Attachments.Add(new Attachment(path));
                }

                using (var client = new SmtpClient(smtpHost, smtpPort))
                {
                    client.EnableSsl = enableSsl;
                    client.UseDefaultCredentials = false;
                    client.Credentials = new NetworkCredential(smtpUser, smtpPassword);
                    client.DeliveryMethod = SmtpDeliveryMethod.Network;
                    client.Timeout = 30000;
                    client.Send(message);
                }
            }
        }
    }
}
