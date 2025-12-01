using DataAccessLayer.Models.Chats;

namespace BusinessLogicLayer.DTOs
{
    public class ChatConversationsDTO
    {
        public Conversation? CurrentConversation { get; set; }
        public List<Conversation> Conversations { get; set; } = [];
    }
}
