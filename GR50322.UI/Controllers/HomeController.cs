using GR50322.UI.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GR50322.UI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        
    }
}
