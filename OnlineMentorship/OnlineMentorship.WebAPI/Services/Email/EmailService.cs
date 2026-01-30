using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace OnlineMentorship.WebApi.Services.Email
{
    public class EmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _fromEmail;
        private readonly string _fromPassword;
        private readonly string _companyName;

        public EmailService(IConfiguration configuration)
        {
            _smtpServer = configuration["Email:SmtpServer"]!;
            _smtpPort = int.Parse(configuration["Email:Port"]!);
            _fromEmail = configuration["Email:From"]!;
            _fromPassword = configuration["Email:Password"]!;
            _companyName = configuration["App:CompanyName"] ?? "Online Mentorship";
        }

        // 1) Korisniku: potvrda rezervacije / zahtjeva
        public async Task SendInviteEmailToUser(string toEmail, string mentorIme, string urlSesije, DateTime datumVrijeme, int trajanjeMin)
        {
            var subject = "Potvrda zakazane konzultacije";
            var body =
$@"Pozdrav,

Zaprimili smo vašu konzultaciju.

Mentor: {mentorIme}
Termin: {datumVrijeme:dd.MM.yyyy. HH:mm}
Trajanje: {trajanjeMin} min

Link online sesije:
{urlSesije}

Lijep pozdrav,
{_companyName}";

            await SendEmailAsync(toEmail, subject, body);
        }

        // 2) Mentoru: obavijest o novoj konzultaciji
        public async Task SendInviteEmailToMentor(string toEmail, string korisnikIme, string urlSesije, DateTime datumVrijeme, int trajanjeMin)
        {
            var subject = "Nova zakazana konzultacija";
            var body =
$@"Pozdrav,

Korisnik {korisnikIme} je zakazao konzultaciju.

Termin: {datumVrijeme:dd.MM.yyyy. HH:mm}
Trajanje: {trajanjeMin} min

Link online sesije:
{urlSesije}

Lijep pozdrav,
{_companyName}";

            await SendEmailAsync(toEmail, subject, body);
        }

        // 3) Korisniku: status promijenjen (ako ikad koristiš prihvaceno/odbijeno)
        public async Task SendStatusEmailToUser(string toEmail, string mentorIme, DateTime datumVrijeme, int trajanjeMin, string status, string? urlSesije)
        {
            var subject = "Ažuriranje konzultacije";
            var urlTxt = string.IsNullOrWhiteSpace(urlSesije) ? "(nije dostupno)" : urlSesije;

            var body =
$@"Pozdrav,

Mentor {mentorIme} je ažurirao vašu konzultaciju.

Status: {status}
Termin: {datumVrijeme:dd.MM.yyyy. HH:mm}
Trajanje: {trajanjeMin} min
Link sesije: {urlTxt}

Lijep pozdrav,
{_companyName}";

            await SendEmailAsync(toEmail, subject, body);
        }

        // 4) Mentor poziv na registraciju (ako to koristiš)
        public async Task SendMentorInviteToRegister(string toEmail, string mentorImePrezime, string registerUrl)
        {
            var subject = "Poziv na registraciju mentora";
            var body =
$@"Pozdrav {mentorImePrezime},

Administrator vas je dodao kao mentora u sustav.

Registrirajte se s OVIM emailom:
{toEmail}

Link za registraciju:
{registerUrl}

Lijep pozdrav,
{_companyName}";

            await SendEmailAsync(toEmail, subject, body);
        }

        // 5) Ocjena (ako želiš obavijestiti mentora)
        public async Task SendOcjenaEmail(string toEmail, string korisnikIme, int ocjena, string? komentar)
        {
            var subject = "Nova ocjena konzultacije";
            var safeKomentar = string.IsNullOrWhiteSpace(komentar) ? "(nema komentara)" : komentar.Trim();

            var body =
$@"Pozdrav,

Primili ste novu ocjenu konzultacije.

Korisnik: {korisnikIme}
Ocjena: {ocjena}/5
Komentar: {safeKomentar}

Lijep pozdrav,
{_companyName}";

            await SendEmailAsync(toEmail, subject, body);
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var message = new MailMessage(_fromEmail, toEmail)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = false
            };

            using var client = new SmtpClient(_smtpServer, _smtpPort)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(_fromEmail, _fromPassword)
            };

            await client.SendMailAsync(message);
        }
    }
}
