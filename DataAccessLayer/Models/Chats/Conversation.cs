using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;

namespace DataAccessLayer.Models.Chats
{
    public class Conversation : BaseEntityWithImage
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        public string? Name { get; set; }

        public virtual ICollection<Message> Messages { get; set; } = [];
        public virtual ICollection<UserConversation> UserConversations { get; set; } = [];
    }
}