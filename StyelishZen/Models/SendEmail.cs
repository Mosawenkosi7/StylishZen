using System.Net;
using System.Net.Mail;

namespace StyelishZen.Models
{
    public class SendEmail : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string message)
        {

            string mail = "Mosamsiza.29@gmail.com";
            string psd = "wbpz ssdp unzj bjcv";

            var client = new SmtpClient("smtp.gmail.com", 587)
            {
                EnableSsl = true,
                Credentials = new NetworkCredential(mail, psd)
            };

            return client.SendMailAsync(
                new MailMessage(from: mail,
                                to: email,
                                subject,
                                message

                ));


        }
    }
}
