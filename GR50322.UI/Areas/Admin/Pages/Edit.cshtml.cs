using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using GR50322.Domain.Entities;
using GR50322.UI.Data;

namespace GR50322.UI.Areas.Admin.Pages;

public class EditModel : PageModel
{
    private readonly TempDbContext _context;

    public EditModel(TempDbContext context)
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
        Pizza = pizza;
        return Page();
    }

    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see https://aka.ms/RazorPagesCRUD.
    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        _context.Attach(Pizza).State = EntityState.Modified;

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!PizzaExists(Pizza.Id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return RedirectToPage("./Index");
    }

    private bool PizzaExists(int id)
    {
        return _context.Pizzas.Any(e => e.Id == id);
    }
}
