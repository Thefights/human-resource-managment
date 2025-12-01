using BusinessLogicLayer.DTOs.FilterDTOs;
using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Guests
{
    public class BlogController(IBlogService _blogService)
        : GetController<Blog, BlogFilterDTO>(_blogService)
    {
        public override async Task<IActionResult> Details(int id)
        {
            ViewData["RecentBlogs"] = await _blogService.GetTop5RecentBlogsAsync();
            return await base.Details(id);
        }
    }
}
