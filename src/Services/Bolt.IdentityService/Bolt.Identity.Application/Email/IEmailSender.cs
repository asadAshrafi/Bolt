namespace Bolt.Identity.Application.Email
{
    public interface IEmailSender
    {
        Task SendEmailVerificationAsync(string toEmail, string verificationLink);
    }
}
