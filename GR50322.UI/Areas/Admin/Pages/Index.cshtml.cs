using GR50322.Domain.Entities;
using GR50322.UI.Data;
using GR50322.UI.Services;
using GR50322.UI.TagHelpers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace GR50322.UI.Areas.Admin.Pages;

[Authorize(Policy ="admin")]
public class IndexModel : PageModel
{
   
    private readonly IProductService _productService;

    public IndexModel(IProductService productService)
    {
        
        _productService = productService;
    }

    public IList<Pizza> Pizza { get; set; } = default!;

    public int CurrentPage { get; set; } = 1;
    public int TotalPages { get; set; } = 1;

    public async Task OnGetAsync(int? pageNo=1)
    {
        var response = await _productService.GetProductListAsync(null, pageNo.Value);
        if (response.Success)
        {
            Pizza = response.Data.Items;
            CurrentPage = response.Data.CurrentPage;
            TotalPages = response.Data.TotalPages;
        }
        
    }
}

