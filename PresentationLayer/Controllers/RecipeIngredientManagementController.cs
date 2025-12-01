using BusinessLogicLayer.Interfaces.Services;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Models.Dishes;
using Microsoft.AspNetCore.Mvc;

namespace PresentationLayer.Controllers
{
    public class RecipeIngredientManagementController(
        IRecipeIngredientService _recipeIngredientService,
        IDishService _dishService,
        IIngredientService _ingredientService
        ) : Controller
    {
        [HttpGet]
        public async Task<IActionResult> Index(int dishId)
        {
            var recipeIngredients = await _recipeIngredientService.GetAllByDishIdAsync(dishId);
            ViewData["Dish"] = await _dishService.GetByIdAsync(dishId);
            ViewData["AllIngredients"] = await _ingredientService.GetAllAsync();

            return View("Index", recipeIngredients);
        }

        [HttpPost]
        public async Task<IActionResult> Manage(int dishId, List<RecipeIngredient> ingredients)
        {
            for (int i = 0; i < ingredients.Count; i++)
            {
                ModelState.Remove($"ingredients[{i}].IngredientQuantity");
            }

            if (!ModelState.IsValid)
            {
                var dish = await _dishService.GetByIdAsync(dishId);
                var allIngredients = await _ingredientService.GetAllAsync();
                ViewBag.Dish = dish;
                ViewBag.AllIngredients = allIngredients;
                return View("Manage", ingredients);
            }

            await _recipeIngredientService.UpdateAsync(dishId, ingredients);
            return RedirectToAction("Index", "DishManagement");
        }
    }
}
