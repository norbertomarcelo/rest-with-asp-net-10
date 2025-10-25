using Microsoft.AspNetCore.Mvc;

namespace RestWithDotNet10.Controllers;

public class PersonController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
