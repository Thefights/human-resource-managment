using BusinessLogicLayer.DTOs.FilterDTOs;
using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Gridify;

namespace GuestPresentationLayer.Pages.Blog
{
    public class IndexModel : PageModel
    {
        private readonly IBlogService _blogService;

        public IndexModel(IBlogService blogService)
        {
            _blogService = blogService;
        }

        public Paging<DataAccessLayer.Models.Blog> Blogs { get; set; } = new(0, new List<DataAccessLayer.Models.Blog>());
        
        [BindProperty(SupportsGet = true)]
        public BlogFilterDTO Filter { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                Filter.Page = Math.Max(Filter.Page, 1);
                
                if (Filter.PageSize <= 0)
                {
                    Filter.PageSize = 8; 
                }

                Blogs = await _blogService.GetAllPaginatedAsync(Filter);

                ViewData["Page"] = Filter.Page;
                ViewData["PageSize"] = Filter.PageSize;
                ViewData["TotalCount"] = Blogs.Count;
                ViewData["EndPage"] = Filter.PageSize <= 0
                    ? 1
                    : (int)Math.Ceiling((double)Blogs.Count / Filter.PageSize);
                ViewData["CanChangePageSize"] = false; 

                ViewData["BlogTitle"] = Filter.BlogTitle;
            }
            catch (Exception)
            {
                Blogs = new Paging<DataAccessLayer.Models.Blog>(0, new List<DataAccessLayer.Models.Blog>());
                
                ViewData["Page"] = 1;
                ViewData["PageSize"] = Filter.PageSize;
                ViewData["TotalCount"] = 0;
                ViewData["EndPage"] = 1;
                ViewData["CanChangePageSize"] = false;
                ViewData["BlogTitle"] = Filter.BlogTitle;
            }
        }
    }
}
