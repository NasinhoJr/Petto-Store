using Microsoft.AspNetCore.Identity.UI.Services;

namespace Petto.Roles
{
    public class EmailSender:IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string htmlMessage)
        {
            return Task.CompletedTask;
        }
    }
}
