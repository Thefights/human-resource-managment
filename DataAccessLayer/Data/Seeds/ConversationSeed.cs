using DataAccessLayer.Models.Chats;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DataAccessLayer.Data.Seeds
{
    public static class ConversationSeed
    {
        public static DataBuilder GenerateConversationSeed(this EntityTypeBuilder entityBuilder)
        {
            var entities = new List<Conversation>
            {
                new() { Id = 1, Name = "Leader Group", Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif" },
                new() { Id = 2, Name = "Waiters Group", Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif" },
                new() { Id = 3, Name = "Marketings Group", Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif" },
                new() { Id = 4, Name = "Chefs Group", Image = "https://i.ibb.co/LdyWHyph/59bae48f-77c6-4f62-8d19-add4a8f16feb-jpg.gif" },
            };


            return entityBuilder.HasData(entities);
        }

        public static DataBuilder GenerateUserConversationSeed(this EntityTypeBuilder entityBuider)
        {
            var entities = new List<UserConversation>
            {
                new UserConversation { UserId = 1, ConversationId = 1, IsLead = true, JoinedAt = new DateTime(2025, 05, 20) },
                new UserConversation { UserId = 2, ConversationId = 1, IsLead = false, JoinedAt = new DateTime(2025, 05, 20) },
                new UserConversation { UserId = 3, ConversationId = 1, IsLead = false, JoinedAt = new DateTime(2025, 05, 20) },
                new UserConversation { UserId = 4, ConversationId = 1, IsLead = false, JoinedAt = new DateTime(2025, 05, 20) },

                new UserConversation { UserId = 2, ConversationId = 2, IsLead = true, JoinedAt = new DateTime(2025, 05, 20) },
                new UserConversation { UserId = 3, ConversationId = 3, IsLead = true, JoinedAt = new DateTime(2025, 05, 20) },
                new UserConversation { UserId = 4, ConversationId = 4, IsLead = true, JoinedAt = new DateTime(2025, 05, 20) },
            };

            return entityBuider.HasData(entities);
        }
    }
}
