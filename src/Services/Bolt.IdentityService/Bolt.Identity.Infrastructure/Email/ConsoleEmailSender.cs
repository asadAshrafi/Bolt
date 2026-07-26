using Bolt.Identity.Application.Email;
using Microsoft.Extensions.Logging;

namespace Bolt.Identity.Infrastructure.Email
{
    public class ConsoleEmailSender : IEmailSender
    {
        private readonly ILogger<ConsoleEmailSender> _logger;

        public ConsoleEmailSender(ILogger<ConsoleEmailSender> logger)
        {
            _logger = logger;
        }

        public Task SendEmailVerificationAsync(string toEmail, string verificationLink)
        {
            _logger.LogInformation(
                "[STUB EMAIL] Verification link for {Email}: {Link}",
                toEmail, verificationLink);

            return Task.CompletedTask;
        }
    }
}
