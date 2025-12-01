using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.Users;

namespace BusinessLogicLayer.Interfaces.Services.UserServices
{
    public interface IUserService : ICrudService<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User> GetCurrentUserProfileAsync();
        Task ResendPasswordAsync(int id);
    }
}