using BusinessLogicLayer.DTOs.FilterDTOs;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Models.Dishes;
using Gridify;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Guests
{
    public class MenuController(IDishService dishService, IDishCategoryService dishCategoryService)
        : GetController<Dish, MenuFilterDTO>(dishService)
    {
        protected override async Task SetViewDataForGetAllAsync(Paging<Dish> paging, MenuFilterDTO filterDTO)
        {
            var cateogories = await dishCategoryService.GetAllAsync();
            ViewData["ListCategoryName"] = cateogories.Select(c => c.Name).ToList();

            await base.SetViewDataForGetAllAsync(paging, filterDTO);
        }
    }
}