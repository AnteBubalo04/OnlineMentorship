using System.Net;
using System.Net.Mail;

namespace WebApp.Services
{
    public class EmailSender
    {
        private readonly IConfiguration _cfg;

        public EmailSender(IConfiguration cfg)
        {
            _cfg = cfg;
        }

        public async Task SendMentorInviteAsync(string toEmail, string mentorImePrezime)
        {
            var from = _cfg["Email:From"]!;
            var pass = _cfg["Email:Password"]!;
            var host = _cfg["Email:SmtpServer"]!;
            var port = int.Parse(_cfg["Email:Port"]!);

            var registerUrl = _cfg["App:RegisterUrl"] ?? "http://localhost:7200/Account/Register";
            var company = _cfg["App:CompanyName"] ?? "Online Mentorship";

            var subject = "Poziv na registraciju mentora";
            var body =
$@"Pozdrav {mentorImePrezime},

Administrator vas je dodao kao mentora.

Registrirajte se s ovim emailom: {toEmail}

Link za registraciju:
{registerUrl}

Lijep pozdrav,
{company}";

            var msg = new MailMessage(from, toEmail)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };

            using var client = new SmtpClient(host, port);
            client.EnableSsl = true;
            client.Credentials = new NetworkCredential(from, pass);
            await client.SendMailAsync(msg);
        }
    }
}
