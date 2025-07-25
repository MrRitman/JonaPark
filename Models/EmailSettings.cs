
namespace JonaPark.Models
{
    public class EmailSettings
    {
        

        public string SmtpServer { get; set; }
        public int Port { get; set; }
        public bool EnableSsl { get; set; }
        public string SenderEmail { get; set; }
        public string SenderName { get; set; }
        public string SenderPassword { get; set; }

        public EmailSettings()
        {
        }

        public EmailSettings(string smtpServer, int port, bool enableSsl, string senderEmail, string senderName, string senderPassword)
        {
            SmtpServer = smtpServer;
            Port = port;
            EnableSsl = enableSsl;
            SenderEmail = senderEmail;
            SenderName = senderName;
            SenderPassword = senderPassword;
        }

        public override bool Equals(object? obj)
        {
            return obj is EmailSettings settings &&
                   SmtpServer == settings.SmtpServer &&
                   Port == settings.Port &&
                   EnableSsl == settings.EnableSsl &&
                   SenderEmail == settings.SenderEmail &&
                   SenderName == settings.SenderName &&
                   SenderPassword == settings.SenderPassword;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(SmtpServer, Port, EnableSsl, SenderEmail, SenderName, SenderPassword);
        }
    }
}
