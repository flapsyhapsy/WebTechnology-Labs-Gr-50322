using GR50322.Domain.Entities;
using GR50322.UI.Services;
using Microsoft.AspNetCore.Mvc;

namespace GR50322.UI.Controllers
{
    public class ProductController(ICategoryService categoryService,
                                   IProductService productService) : Controller
    {
        [Route("Catalog")]
        [Route("Catalog/{category}")]
        public async Task<IActionResult> Index(string? category, int pageNo = 1)
        {
            var categoriesResponse = await categoryService.GetCategoryListAsync();
            if (!categoriesResponse.Success)
            {
                return NotFound(categoriesResponse.ErrorMessage);
            }

            ViewData["categories"] = categoriesResponse.Data;

            // передать во ViewData имя текущей категории
            var currentCategory = category == null
                ? "Все"
                : categoriesResponse.Data.FirstOrDefault(c => c.NormalizedName == category)?.Name;
            ViewData["currentCategory"] = currentCategory;

            var result = await productService.GetProductListAsync(category, pageNo);
            var pizzas = result.Data;

            return View(pizzas);
        }
    }
}