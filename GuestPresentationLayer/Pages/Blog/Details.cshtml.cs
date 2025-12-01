using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GuestPresentationLayer.Pages.Blog
{
    public class DetailsModel : PageModel
    {
        private readonly IBlogService _blogService;

        public DetailsModel(IBlogService blogService)
        {
            _blogService = blogService;
        }

        public DataAccessLayer.Models.Blog Blog { get; set; } = new();
        public List<DataAccessLayer.Models.Blog> RecentBlogs { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                Blog = await _blogService.GetByIdAsync(id);
                RecentBlogs = await _blogService.GetTop5RecentBlogsAsync();
                return Page();
            }
            catch (Exception)
            {
                return NotFound();
            }
        }
    }
}
