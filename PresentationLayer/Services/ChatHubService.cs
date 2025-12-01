using BusinessLogicLayer.Interfaces.Services.ChatServices;
using DataAccessLayer.Models.Chats;
using Microsoft.AspNetCore.SignalR;
using PresentationLayer.Hubs;

namespace PresentationLayer.Services
{
    public class ChatHubService(IConversationService _conversationService, IHubContext<ChatHub> _hubContext)
        : IChatHubService
    {
        public async Task DeleteMessage(int messageId, int conversationId)
        {
            var conversation = await _conversationService.GetByIdAsync(conversationId);
            var groupName = ChatHub.GetDefaultGroupName(conversation);
            await _hubContext.Clients.Group(groupName).SendAsync("MessageDeleted", messageId);
        }

        public async Task CreateMessage(Message message)
        {
            if (message == null)
                return;

            var conversation = await _conversationService.GetByIdAsync(message.ConversationId);
            var groupName = ChatHub.GetDefaultGroupName(conversation);
            await _hubContext.Clients.Group(groupName).SendAsync("MessageReceived", message);
        }

        public async Task UpdateMessage(Message message)
        {
            if (message == null)
                return;

            var conversation = await _conversationService.GetByIdAsync(message.ConversationId);
            var groupName = ChatHub.GetDefaultGroupName(conversation);
            await _hubContext.Clients.Group(groupName).SendAsync("MessageUpdated", new { message.Id, message.Content });
        }
    }
}
