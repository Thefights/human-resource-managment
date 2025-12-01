using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models;

namespace BusinessLogicLayer.Interfaces.Services
{
    public interface IBlogService : ICrudService<Blog>
    {
        Task<List<Blog>> GetTop5RecentBlogsAsync();
    }
}
