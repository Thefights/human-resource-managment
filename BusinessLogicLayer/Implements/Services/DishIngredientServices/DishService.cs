using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Dishes;

namespace BusinessLogicLayer.Implements.Services.DishIngredientServices
{
    public class DishService(IUnitOfWork _unitOfWork)
        : CrudService<Dish>(_unitOfWork, ["DishCategory", "RecipeIngredients.Ingredient"]),
            IDishService;
}
