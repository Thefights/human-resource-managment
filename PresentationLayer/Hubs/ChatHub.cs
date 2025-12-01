using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.ChatServices;
using DataAccessLayer.Models.Chats;
using Microsoft.AspNetCore.SignalR;

namespace PresentationLayer.Hubs
{
    public class ChatHub : Hub
    {
        private readonly ICurrentUserService _currentUserService;
        private readonly IConversationService _conversationService;

        public ChatHub(IServiceProvider serviceProvider) : base()
        {
            _currentUserService = serviceProvider.GetRequiredService<ICurrentUserService>();
            _conversationService = serviceProvider.GetRequiredService<IConversationService>();
        }

        public static string GetDefaultGroupName(Conversation conversation)
        {
            return $"conversation_{conversation.Id}_{conversation.Name}";
        }

        public async Task JoinConversationGroup(int conversationId)
        {
            var conversation = await _conversationService.GetByIdAsync(conversationId);
            if (conversation == null) return;

            var groupName = GetDefaultGroupName(conversation);
            await Groups.AddToGroupAsync(Context.ConnectionId, groupName);
        }
    }
}