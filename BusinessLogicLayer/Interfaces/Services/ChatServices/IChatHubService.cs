using DataAccessLayer.Models.Chats;

namespace BusinessLogicLayer.Interfaces.Services.ChatServices
{
    public interface IChatHubService
    {
        Task CreateMessage(Message message);
        Task DeleteMessage(int messageId, int conversationId);
        Task UpdateMessage(Message message);
    }
}