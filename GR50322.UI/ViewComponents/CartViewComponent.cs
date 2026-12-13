using GR50322.Domain.Models;
using GR50322.UI.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace GR50322.UI.ViewComponents
{
    public class CartViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            var cart = HttpContext.Session.Get<Cart>("cart") ?? new Cart();
            return View(cart);
        }
    }
}
