using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using BusinessLogicLayer.Utils;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Users;

namespace BusinessLogicLayer.Implements.Services.UserServices
{
    public class AuthService(IUnitOfWork _unitOfWork) : IAuthService
    {
        public async Task<User> FindEmailAsync(string email)
        {
            string[] includes = ["Position"];
            var user = await _unitOfWork.Repository<User>().GetByConditionAsync(u => u.Email == email, includes);
            if (user == null)
            {
                throw new InvalidDataException("Email is incorrect");
            }

            return user;
        }

        public async Task<User> LoginAsync(LoginUserDTO loginUserDTO)
        {
            string[] includes = ["Position"];
            var user = await _unitOfWork.Repository<User>().GetByConditionAsync(u => u.Email == loginUserDTO.Email, includes);
            if (user == null || !CryptoUtil.IsPasswordCorrect(loginUserDTO.Password, user.Password))
            {
                throw new InvalidDataException("Email or password is incorrect");
            }

            return user;
        }
    }
}
