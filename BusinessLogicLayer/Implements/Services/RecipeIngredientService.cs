using BusinessLogicLayer.Commons.Exceptions;
using BusinessLogicLayer.Interfaces.Services;
using DataAccessLayer.Interfaces.Base;
using DataAccessLayer.Models.Dishes;

namespace BusinessLogicLayer.Implements.Services
{
    public class RecipeIngredientService(IUnitOfWork unitOfWork) : IRecipeIngredientService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IGenericRepository<RecipeIngredient> _recipeRepo = unitOfWork.Repository<RecipeIngredient>();
        private readonly string[] _defaultIncludes = new[] { "Dish", "Ingredient" };

        public async Task<RecipeIngredient?> GetAsync(int dishId, int ingredientId)
        {
            return await _recipeRepo.GetByConditionAsync(
                e => e.DishId == dishId && e.IngredientId == ingredientId,
                _defaultIncludes);
        }

        public async Task CreateAsync(RecipeIngredient entity)
        {
            var exists = await _recipeRepo.AnyAsync(e =>
                e.DishId == entity.DishId && e.IngredientId == entity.IngredientId);

            if (exists)
                throw new DataConflictException("This recipe ingredient already exists.");

            await _recipeRepo.AddAsync(entity);
            await _unitOfWork.SaveChangeAsync();
        }

        public async Task UpdateAsync(int dishId, List<RecipeIngredient> updatedIngredients)
        {
            var oldIngredients = await _recipeRepo.GetAllAsync(r => r.DishId == dishId);
            var oldDict = oldIngredients.ToDictionary(i => i.IngredientId);
            var updatedDict = updatedIngredients.ToDictionary(i => i.IngredientId);

            foreach (var old in oldIngredients)
            {
                if (!updatedDict.ContainsKey(old.IngredientId))
                    _recipeRepo.Remove(old);
            }

            foreach (var updated in updatedIngredients)
            {
                if (oldDict.TryGetValue(updated.IngredientId, out var existing))
                {
                    existing.IngredientQuantity = updated.IngredientQuantity;
                    _recipeRepo.Update(existing);
                }
                else
                {
                    await _recipeRepo.AddAsync(updated);
                }
            }

            await _unitOfWork.SaveChangeAsync();
        }

        public async Task<List<RecipeIngredient>> GetAllByDishIdAsync(int dishId)
        {
            return await _recipeRepo.GetAllAsync(e => e.DishId == dishId, _defaultIncludes);
        }
    }
}