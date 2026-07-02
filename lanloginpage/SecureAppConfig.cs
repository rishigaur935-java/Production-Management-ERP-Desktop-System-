using System;
using System.Configuration;

namespace lanloginpage
{
    /// <summary>
    /// Reads secrets from environment variables or App.config appSettings.
    /// Do not hardcode SMTP/email passwords in source code.
    /// Recommended environment variables:
    /// LAN_SMTP_EMAIL, LAN_SMTP_PASSWORD, LAN_SMTP_HOST, LAN_SMTP_PORT, LAN_SMTP_ENABLE_SSL
    /// </summary>
    public static class SecureAppConfig
    {
        public static string GetSetting(string key, string fallback = "")
        {
            string value = Environment.GetEnvironmentVariable(key);
            if (!string.IsNullOrWhiteSpace(value))
                return value.Trim();

            try
            {
                value = ConfigurationManager.AppSettings[key];
                if (!string.IsNullOrWhiteSpace(value))
                    return value.Trim();
            }
            catch
            {
                // Ignore configuration lookup failures and use fallback.
            }

            return fallback ?? string.Empty;
        }

        public static string SmtpHost
        {
            get { return GetSetting("LAN_SMTP_HOST", "smtp.gmail.com"); }
        }

        public static int SmtpPort
        {
            get
            {
                int port;
                return int.TryParse(GetSetting("LAN_SMTP_PORT", "587"), out port) ? port : 587;
            }
        }

        public static bool SmtpEnableSsl
        {
            get
            {
                bool enabled;
                return bool.TryParse(GetSetting("LAN_SMTP_ENABLE_SSL", "true"), out enabled) ? enabled : true;
            }
        }

        public static string SmtpEmail
        {
            get { return GetSetting("LAN_SMTP_EMAIL", string.Empty); }
        }

        public static string SmtpPassword
        {
            get { return GetSetting("LAN_SMTP_PASSWORD", string.Empty).Replace(" ", string.Empty); }
        }

        public static bool IsSmtpConfigured
        {
            get
            {
                return !string.IsNullOrWhiteSpace(SmtpHost)
                    && SmtpPort > 0
                    && !string.IsNullOrWhiteSpace(SmtpEmail)
                    && !string.IsNullOrWhiteSpace(SmtpPassword);
            }
        }

        public static string MissingSmtpMessage
        {
            get
            {
                return "SMTP settings are missing. Set Windows environment variables LAN_SMTP_EMAIL and LAN_SMTP_PASSWORD. Optional: LAN_SMTP_HOST, LAN_SMTP_PORT, LAN_SMTP_ENABLE_SSL.";
            }
        }
    }
}
