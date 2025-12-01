using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.Chats;
using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Interfaces.Services.ChatServices
{
    public interface IMessageService : ICrudService<Message>
    {
        Task AddWithImagesAsync(Message message, List<IFormFile> files);
    }
}