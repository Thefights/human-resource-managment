using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Models.Dishes;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GuestPresentationLayer.Pages.Menu
{
    public class DetailsModel : PageModel
    {
        private readonly IDishService _dishService;

        public DetailsModel(IDishService dishService)
        {
            _dishService = dishService;
        }

        public Dish Dish { get; set; } = null!;

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                var dish = await _dishService.GetByIdAsync(id);
                if (dish == null)
                {
                    return NotFound();
                }

                Dish = dish;
                return Page();
            }
            catch (Exception)
            {
                // Log the error if needed
                return NotFound();
            }
        }
    }
}
