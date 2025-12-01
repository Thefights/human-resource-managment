using BusinessLogicLayer.DTOs.FilterDTOs;
using BusinessLogicLayer.Interfaces.Services.DishIngredientServices;
using DataAccessLayer.Models.Dishes;
using Gridify;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace GuestPresentationLayer.Pages.Menu
{
    public class IndexModel : PageModel
    {
        private readonly IDishService _dishService;
        private readonly IDishCategoryService _dishCategoryService;

        public IndexModel(IDishService dishService, IDishCategoryService dishCategoryService)
        {
            _dishService = dishService;
            _dishCategoryService = dishCategoryService;
        }

        public Paging<Dish> Dishes { get; set; } = new();
        public List<string> CategoryNames { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public MenuFilterDTO Filter { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                Filter.Page = Math.Max(Filter.Page, 1);

                Dishes = await _dishService.GetAllPaginatedAsync(Filter);

                var categories = await _dishCategoryService.GetAllAsync();
                CategoryNames = categories.Select(c => c.Name ?? string.Empty).ToList();

                ViewData["Page"] = Filter.Page;
                ViewData["PageSize"] = Filter.PageSize;
                ViewData["TotalCount"] = Dishes.Count;
                ViewData["EndPage"] = Filter.PageSize <= 0
                    ? 1
                    : (int)Math.Ceiling((double)Dishes.Count / Filter.PageSize);
                ViewData["CanChangePageSize"] = false;

                ViewData["Name"] = Filter.Name;
                ViewData["Category"] = Filter.Category;

                ViewData["ListCategoryName"] = CategoryNames;

                return Page();
            }
            catch (Exception)
            {
                Dishes = new Paging<Dish>(0, new List<Dish>());
                CategoryNames = new List<string>();

                ViewData["Page"] = 1;
                ViewData["PageSize"] = Filter.PageSize;
                ViewData["TotalCount"] = 0;
                ViewData["EndPage"] = 1;
                ViewData["CanChangePageSize"] = false;
                ViewData["Name"] = Filter.Name;
                ViewData["Category"] = Filter.Category;
                ViewData["ListCategoryName"] = CategoryNames;

                ViewData["ErrorMessage"] = "An error occurred while loading the menu. Please try again.";

                return Page();
            }
        }
    }
}
