using GymManagmentMVC02.MailHelpers;
using GymManagmentMVC02.Services.Interfaceis;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;
using IMailService = GymManagmentMVC02.Services.Interfaceis.IMailService;


namespace GymManagmentMVC02.Services.Implementation
{
    public class MailService : IMailService
    {
        public async Task SendEmailAsync(Email email)
        {
            var mail = new MimeMessage() { Subject = email.Subject };
            mail.From.Add(new MailboxAddress("Gym System", "roomsmart351@gmail.com")) ;
            mail.To.Add(MailboxAddress.Parse(email.To));
            mail.Body = new TextPart("html") { Text = email.Body };
            //Mail Server=>google
            //Protocole=>smtp

            using var smtp = new SmtpClient();
            await smtp.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await smtp.AuthenticateAsync("roomsmart351@gmail.com", "Write gmailPassWord");
            await smtp.SendAsync(mail);
            await smtp.DisconnectAsync(true);
        }
    }
}
