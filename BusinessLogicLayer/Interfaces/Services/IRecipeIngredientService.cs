using DataAccessLayer.Models.Dishes;

namespace BusinessLogicLayer.Interfaces.Services
{
    public interface IRecipeIngredientService
    {
        Task<RecipeIngredient?> GetAsync(int dishId, int ingredientId);
        Task CreateAsync(RecipeIngredient entity);
        Task UpdateAsync(int dishId, List<RecipeIngredient> updatedEntity);
        Task<List<RecipeIngredient>> GetAllByDishIdAsync(int dishId);
    }
}
