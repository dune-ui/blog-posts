using Microsoft.AspNetCore.Mvc;

namespace TailwindMvc.Controllers;

public class HomeController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
