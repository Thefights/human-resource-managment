using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using BusinessLogicLayer.Interfaces.Services.ImportServices;
using DataAccessLayer.Models.Ingredients;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class ImportManagementController(IImportService _importService, ICurrentUserService _currentUserService,
        IIngredientService _ingredientService, IIngredientCategoryService _ingredientCategoryService) :
        CrudController<Import>(_importService)
    {
        private readonly ICurrentUserService _currentUserService = _currentUserService;
        private readonly IIngredientService _ingredientService = _ingredientService;
        private readonly IIngredientCategoryService _ingredientCategoryService = _ingredientCategoryService;
        public override async Task<IActionResult> PostCreate(Import entity, IFormFile? file = null)
        {
            entity.UserId = _currentUserService.UserId;
            ModelState.Remove(nameof(entity.UserId));
            return await base.PostCreate(entity, file);
        }

        public override async Task<IActionResult> PostEdit(Import entity, IFormFile? file = null)
        {
            entity.UserId = _currentUserService.UserId;
            ModelState.Remove(nameof(entity.UserId));
            return await base.PostEdit(entity, file);
        }

        protected override async Task SetViewDataForCreateAsync(Import? entity = null)
        {
            var categories = await _ingredientCategoryService.GetAllAsync();
            var ingredients = await _ingredientService.GetAllAsync();

            ViewData["IngredientCategories"] = categories.Select(c => new SelectListItem
            {
                Value = c.Id.ToString(),
                Text = c.Name
            }).ToList();
            ViewData["Ingredients"] = ingredients
                .Select(i => new { i.Id, i.Name, i.IngredientCategoryId })
                .ToList();
        }

        protected override async Task SetViewDataForUpdateAsync(Import? entity = null)
        {
            var ingredients = await _ingredientService.GetAllAsync();
            ViewData["Ingredients"] = ingredients.Select(i => new SelectListItem
            {
                Value = i.Id.ToString(),
                Text = i.Name
            }).ToList();
        }
    }
}
