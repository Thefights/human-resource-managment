using BusinessLogicLayer.Commons;
using BusinessLogicLayer.DTOs.FilterDTOs;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Ingredients;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class IngredientManagementController(IIngredientService _ingredientService, IIngredientCategoryService _ingredientCategoryService, AppConfiguration _configuration)
        : CrudController<Ingredient, IngredientFilterDTO>(_ingredientService, _configuration)
    {
        protected override async Task SetViewDataForCreateAsync(Ingredient? entity = null)
        {
            var categories = await _ingredientCategoryService.GetAllAsync();
            ViewData["IngredientCategories"] = new SelectList(categories, "Id", "Name");
            ViewData["UnitOfMeasures"] = new SelectList(Enum.GetValues(typeof(UnitOfMeasureEnum)));
        }

        protected override async Task SetViewDataForUpdateAsync(Ingredient? entity = null)
        {
            var categories = await _ingredientCategoryService.GetAllAsync();
            ViewData["IngredientCategories"] = new SelectList(categories, "Id", "Name");
            ViewData["UnitOfMeasures"] = new SelectList(Enum.GetValues(typeof(UnitOfMeasureEnum)));
        }
    }
}
