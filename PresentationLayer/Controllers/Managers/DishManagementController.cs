using BusinessLogicLayer.Commons;
using BusinessLogicLayer.Commons.Filters;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Models.Dishes;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class DishManagementController(
        IDishService _dishService,
        IDishCategoryService _dishCategoryService,
        AppConfiguration _configuration)
        : CrudController<Dish, FilterDTO>(_dishService, _configuration)
    {

        protected override async Task SetViewDataForCreateAsync(Dish? entity = null)
        {
            var categories = await _dishCategoryService.GetAllAsync();
            ViewBag.DishCategories = new SelectList(categories, "Id", "Name");

            await base.SetViewDataForCreateAsync(entity);
        }

        protected override async Task SetViewDataForUpdateAsync(Dish? entity = null)
        {
            var categories = await _dishCategoryService.GetAllAsync();
            ViewBag.DishCategories = new SelectList(categories, "Id", "Name");
            await base.SetViewDataForUpdateAsync(entity);
        }
    }
}
