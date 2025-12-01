using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Models.Dishes;
using PresentationLayer.Controllers.Abstractions;

namespace PresentationLayer.Controllers.Managers
{
    public class DishCategoryManagementController(
        IDishCategoryService _dishCategoryService) :
        CrudController<DishCategory>
        (_dishCategoryService)
    {
    }
}
