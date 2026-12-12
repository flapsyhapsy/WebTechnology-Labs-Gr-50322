using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GR50322.Domain.Entities;
using GR50322.UI.Data;

namespace GR50322.UI.Areas.Admin.Pages;

public class DeleteModel : PageModel
{
    private readonly TempDbContext _context;

    public DeleteModel(TempDbContext context)
    {
        _context = context;
    }

    [BindProperty]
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

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id is null)
        {
            return NotFound();
        }

        var pizza = await _context.Pizzas.FindAsync(id);
        if (pizza != null)
        {
            Pizza = pizza;
            _context.Pizzas.Remove(Pizza);
            await _context.SaveChangesAsync();
        }

        return RedirectToPage("./Index");
    }
}
