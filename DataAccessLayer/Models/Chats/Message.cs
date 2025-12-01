using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Models.Users;

namespace DataAccessLayer.Models.Chats
{
    public class Message : AuditableEntity
    {
        [MessageRequired]
        [MessageMaxLength(1000)]
        public string? Content { get; set; }

        public List<string> Images { get; set; } = [];

        [MessageRequired]
        public int UserId { get; set; }

        [MessageRequired]
        public int ConversationId { get; set; }

        public virtual User? User { get; set; }
        public virtual Conversation? Conversation { get; set; }
    }
}