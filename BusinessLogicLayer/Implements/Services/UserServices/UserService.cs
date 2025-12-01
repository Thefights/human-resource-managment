using BusinessLogicLayer.Commons.Exceptions;
using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.UserServices;
using BusinessLogicLayer.Utils;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Interfaces.Services;
using DataAccessLayer.Models.Users;

namespace BusinessLogicLayer.Implements.Services.UserServices
{
    public class UserService(IUnitOfWork unitOfWork,
        IEmailService emailService,
        ICurrentUserService currentUserService)
            : CrudService<User>(unitOfWork, ["Position"]), IUserService
    {
        public async Task<User> GetCurrentUserProfileAsync()
        {
            var user = await _unitOfWork.Repository<User>().GetByIdAsync(currentUserService.UserId, ["Position", "UserConversations.Conversation.Messages", "UserConversations.LastMessage"]);
            if (user == null)
            {
                throw new DataNotFoundException("User not found");
            }

            user.Image ??= "https://via.placeholder.com/150";
            return user;
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _unitOfWork.Repository<User>()
                .GetByConditionAsync(u => u.Email == email, _includes);
        }

        public async Task ResendPasswordAsync(int id)
        {
            var user = await _unitOfWork.Repository<User>().GetByIdAsync(id);
            if (user == null)
            {
                throw new DataNotFoundException("User not found");
            }

            var newPassword = StringUtil.GenerateRandomPassword();
            user.Password = CryptoUtil.EncryptPassword(newPassword);
            await emailService.SendNewPasswordMail(user.Email!, newPassword);

            _unitOfWork.Repository<User>().Update(user);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}