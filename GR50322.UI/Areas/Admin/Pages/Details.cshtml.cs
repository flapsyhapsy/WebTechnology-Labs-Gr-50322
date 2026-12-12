using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GR50322.Domain.Entities;
using GR50322.UI.Data;

namespace GR50322.UI.Areas.Admin.Pages;

public class DetailsModel : PageModel
{
    private readonly TempDbContext _context;
    public DetailsModel(TempDbContext context)
    {
        _context = context;
    }

    public Pizza Pizza { get; set; } = default!;

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pizza = await _context.Pizzas.FirstOrDefaultAsync(m => m.Id == id);
        if (pizza is null)
        {
            return NotFound();
        }
        else
        {
            Pizza = pizza;
        }

        return Page();
    }
}
