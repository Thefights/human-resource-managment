using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.Chats;

namespace BusinessLogicLayer.Interfaces.Services.ChatServices
{
    public interface IConversationService : IGetService<Conversation>
    {
        Task<List<UserConversation>> GetAllUserConversationByUserIdAsync(int userId);
        Task AddUserToConversationBasedOnRoleAsync(int userId);
    }
}