namespace DataAccessLayer.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendNewPasswordMail(string email, string password);
    }
}
