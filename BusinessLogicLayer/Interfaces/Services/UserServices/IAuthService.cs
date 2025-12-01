using BusinessLogicLayer.DTOs;
using DataAccessLayer.Models.Users;

namespace BusinessLogicLayer.Interfaces.Services.UserServices
{
    public interface IAuthService
    {
        Task<User> LoginAsync(LoginUserDTO loginUserDTO);
        Task<User> FindEmailAsync(string email);
    }
}
