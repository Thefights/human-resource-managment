using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Models.Ingredients;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class IngredientCategoryManagementController(IIngredientCategoryService _ingredientCategoryService)
        : CrudController<IngredientCategory>(_ingredientCategoryService);
}
