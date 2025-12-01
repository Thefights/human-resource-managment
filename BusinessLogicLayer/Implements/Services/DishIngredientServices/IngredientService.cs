using BusinessLogicLayer.Implements.Base;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Ingredients;

namespace BusinessLogicLayer.Implements.Services.DishIngredientServices
{
    public class IngredientService(IUnitOfWork _unitOfWork) : CrudService<Ingredient>(_unitOfWork, ["IngredientCategory"]), IIngredientService;
}
