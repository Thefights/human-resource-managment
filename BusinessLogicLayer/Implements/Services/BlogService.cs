using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models;

namespace BusinessLogicLayer.Implements.Services
{
    public class BlogService(IUnitOfWork unitOfWork)
        : CrudService<Blog>(unitOfWork, ["User"]),
            IBlogService
    {
        public async Task<List<Blog>> GetTop5RecentBlogsAsync()
        {
            var blogs = await GetAllAsync();
            return blogs.OrderByDescending(blog => blog.PublicationDate)
                .Take(5)
                .ToList();
        }
    }
}
