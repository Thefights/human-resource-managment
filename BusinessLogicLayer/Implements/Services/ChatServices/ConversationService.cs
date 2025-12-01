using BusinessLogicLayer.Commons.Exceptions;
using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.ChatServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Chats;
using DataAccessLayer.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace BusinessLogicLayer.Implements.Services.ChatServices
{
    public class ConversationService(IUnitOfWork _unitOfWork, ICurrentUserService _currentUserService)
        : GetService<Conversation>(_unitOfWork, ["Messages.User", "UserConversations"]), IConversationService
    {
        public async Task AddUserToConversationBasedOnRoleAsync(int userId)
        {
            var user = await _unitOfWork.Repository<User>()
                .GetByIdAsync(userId, ["Position"]);

            if (user == null || user.Position == null)
                return;

            var samePositionConversation = await _unitOfWork.Repository<UserConversation>()
                .GetAllQueryable(["User.Position"])
                .Where(uc => uc.IsLead)
                .FirstOrDefaultAsync(uc => uc.User!.Position!.Id == user.Position.Id);

            if (samePositionConversation == null)
                return;

            await _unitOfWork.Repository<UserConversation>().AddAsync(new()
            {
                UserId = userId,
                ConversationId = samePositionConversation.ConversationId
            });
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task<List<UserConversation>> GetAllUserConversationByUserIdAsync(int userId)
        {
            var userConversation = await _unitOfWork.Repository<UserConversation>()
                .GetAllAsync(uc => uc.UserId == userId, ["Conversation.Messages.User", "User"]);
            return userConversation;
        }

        public override async Task<Conversation> GetByIdAsync(int id)
        {
            var userId = _currentUserService.UserId;

            var conversation = await base.GetByIdAsync(id);

            var userConversation = await _unitOfWork.Repository<UserConversation>()
                .GetByConditionAsync(uc => uc.UserId == userId && uc.ConversationId == conversation.Id);
            if (userConversation == null)
                throw new DataNotFoundException("The conversation is not found in current user");

            var lastMessage = conversation.Messages.OrderByDescending(m => m.CreationDate).FirstOrDefault();
            if (lastMessage != null)
            {
                userConversation.LastMessageId = lastMessage.Id;
                userConversation.LastReadAt = DateTime.Now;
                _unitOfWork.Repository<UserConversation>().Update(userConversation);
                await _unitOfWork.SaveChangeAsync();
            }

            return conversation;
        }
    }
}
