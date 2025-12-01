using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Models.Users;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Models.Chats
{
    [PrimaryKey(nameof(UserId), nameof(ConversationId))]
    public class UserConversation : Entity
    {
        [Required]
        public int UserId { get; set; }
        public virtual User? User { get; set; }

        [Required]
        public int ConversationId { get; set; }
        public virtual Conversation? Conversation { get; set; }

        public bool IsLead { get; set; } = false;

        public DateTime JoinedAt { get; set; } = DateTime.Now;

        public int? LastMessageId { get; set; } = null;
        public DateTime? LastReadAt { get; set; } = null;

        [DeleteBehavior(DeleteBehavior.NoAction)]
        public virtual Message? LastMessage { get; set; }
    }
}