using BusinessLogicLayer.Commons;
using BusinessLogicLayer.DTOs.FilterDTOs;
using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Marketings
{
    public class BlogManagementController(IBlogService _blogService, ICurrentUserService _currentUserService, AppConfiguration _config)
        : CrudController<Blog, BlogFilterDTO>(_blogService, _config)
    {
        protected override Task SetViewDataForCreateAsync(Blog? entity = null)
        {
            var blogTypes = Enum.GetValues(typeof(BlogTypeEnum))
                           .Cast<BlogTypeEnum>()
                           .Select(e => new { Value = (int)e, Text = e.ToString() });

            ViewData["BlogTypes"] = new SelectList(blogTypes, "Value", "Text");

            return base.SetViewDataForCreateAsync(entity);
        }

        protected override Task SetViewDataForUpdateAsync(Blog? entity = null)
        {
            var blogTypes = Enum.GetValues(typeof(BlogTypeEnum))
                           .Cast<BlogTypeEnum>()
                           .Select(e => new { Value = (int)e, Text = e.ToString() });

            ViewData["BlogTypes"] = new SelectList(blogTypes, "Value", "Text");

            return base.SetViewDataForUpdateAsync(entity);
        }

        public override async Task<IActionResult> PostCreate(Blog entity, IFormFile? file = null)
        {
            entity.UserId = _currentUserService.UserId;
            ModelState.Remove(nameof(entity.UserId));
            return await base.PostCreate(entity, file);
        }

        public override async Task<IActionResult> PostEdit(Blog entity, IFormFile? file = null)
        {
            entity.UserId = _currentUserService.UserId;
            return await base.PostEdit(entity, file);
        }
    }
}
