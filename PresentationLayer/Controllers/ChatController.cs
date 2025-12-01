using BusinessLogicLayer.DTOs;
using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.ChatServices;
using DataAccessLayer.Models.Chats;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers
{
    public class ChatController(
        IMessageService _messageService,
        IConversationService _conversationService,
        ICurrentUserService _currentUserService,
        IChatHubService _chatHubService) : Controller
    {
        public async Task<IActionResult> Index()
        {
            var userConversations = await _conversationService.GetAllUserConversationByUserIdAsync(_currentUserService.UserId);
            return View(new ChatConversationsDTO
            {
                Conversations = [.. userConversations.Select(uc => uc.Conversation)],
                CurrentConversation = null
            });
        }

        public async Task<IActionResult> Details(int id)
        {
            var userConversations = await _conversationService.GetAllUserConversationByUserIdAsync(_currentUserService.UserId);
            var currentConversation = await _conversationService.GetByIdAsync(id);
            ViewData["UserId"] = _currentUserService.UserId;
            ViewData["ConversationId"] = id;

            return View(new ChatConversationsDTO
            {
                Conversations = [.. userConversations.Select(uc => uc.Conversation)],
                CurrentConversation = currentConversation
            });
        }

        [HttpPost]
        public async Task<IActionResult> CreateMessage(int conversationId, string content, List<IFormFile> files)
        {
            var message = new Message
            {
                Content = content,
                ConversationId = conversationId,
                UserId = _currentUserService.UserId,
            };
            await _messageService.AddWithImagesAsync(message, files);
            await _chatHubService.CreateMessage(message);
            return Json(null);
        }

        [HttpPost]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var message = await _messageService.GetByIdAsync(id);
            if (message.UserId != _currentUserService.UserId)
            {
                return Json(false);
            }

            await _chatHubService.DeleteMessage(id, message.ConversationId);
            await _messageService.DeleteAsync(id);
            return Json(true);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateMessage(int id, string content)
        {
            var message = await _messageService.GetByIdAsync(id);
            if (message.UserId != _currentUserService.UserId)
            {
                return Json(false);
            }

            message.Content = content;
            await _chatHubService.UpdateMessage(message);
            await _messageService.UpdateAsync(message);
            return Json(true);
        }
    }
}
