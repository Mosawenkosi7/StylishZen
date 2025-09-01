namespace StyelishZen.Models
{
    public interface IEmailSender
    {
        Task SendEmailAsync(string email, string subjet, string message);
    }
}
