using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GR50322.Domain.Entities;
using GR50322.UI.Data;
using GR50322.UI.Services;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GR50322.UI.Areas.Admin.Pages;

public class CreateModel(ICategoryService categoryService, IProductService productService) : PageModel
{
    //private readonly TempDbContext _context;

    //public CreateModel(TempDbContext context)
    //{
    //    _context = context;
    //}

    public async Task<IActionResult> OnGet()
    {
        var categoryListData = await categoryService.GetCategoryListAsync();
        ViewData["CategoryId"] = new SelectList(categoryListData.Data, "Id", "Name");
        return Page();
    }

    [BindProperty]
    public Pizza Pizza { get; set; } = default!;
    [BindProperty]
    public IFormFile? Image { get; set; }
    // To protect from overposting attacks, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }
        await productService.CreateProductAsync(Pizza, Image);
        //_context.Pizzas.Add(Pizza);
        //await _context.SaveChangesAsync();

        return RedirectToPage("./Index");
    }
}
