using DataAccessLayer.Interfaces.Services;
using Microsoft.AspNetCore.Identity.UI.Services;

namespace BusinessLogicLayer.Implements.Services
{
    public class EmailService(IEmailSender emailSender)
        : IEmailService
    {
        public async Task SendNewPasswordMail(string email, string password)
        {
            string subject = "New password from Yama Restaurant Management";
            string body = $"This is your new password: {password}";

            await emailSender.SendEmailAsync(email, subject, body);
        }
    }
}
