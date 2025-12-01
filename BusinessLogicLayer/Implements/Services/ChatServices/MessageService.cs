using BusinessLogicLayer.Commons;
using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.ChatServices;
using BusinessLogicLayer.Utils;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Chats;
using Microsoft.AspNetCore.Http;

namespace BusinessLogicLayer.Implements.Services.ChatServices
{
    public class MessageService(IUnitOfWork _unitOfWork, AppConfiguration _configuration)
        : CrudService<Message>(_unitOfWork), IMessageService
    {
        public async Task AddWithImagesAsync(Message message, List<IFormFile> files)
        {
            List<string?> imagePaths = [];
            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    var image = await ImageUtil.SaveImageAsync(_configuration, file);
                    imagePaths.Add(image);
                }
            }
            message.Images = [.. imagePaths.Where(i => !string.IsNullOrEmpty(i))];
            await _unitOfWork.Repository<Message>().AddAsync(message);
            await _unitOfWork.SaveChangeAsync();
        }
    }
}
