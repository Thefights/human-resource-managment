using BusinessLogicLayer.Interfaces.Base;
using DataAccessLayer.Models.Ingredients;

namespace BusinessLogicLayer.Interfaces.Services.DishIngredientServices
{
    public interface IIngredientService : ICrudService<Ingredient>;
}
