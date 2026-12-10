using GR50322.Domain.Entities;
using GR50322.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GR50322.UI.Controllers
{
    public class ProductController(ICategoryService categoryService,
                                   IProductService productService) : Controller
    {
        public async Task<IActionResult> Index(string? category)
        {
            var categoriesResponse = await categoryService.GetCategoryListAsync();
            ViewData["categories"] = categoriesResponse.Data;

            // передать во ViewData имя текущей категории
            var currentCategory = category == null
            ? "Все"
            : categoriesResponse.Data.FirstOrDefault(c => c.NormalizedName == category)?.Name;
            ViewData["currentCategory"] = currentCategory;


            var result = await productService.GetProductListAsync(category);
            var pizzas = result.Data.Items;

            return View(pizzas);
        }
    }
}
