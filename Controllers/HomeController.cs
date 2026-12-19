using Microsoft.AspNetCore.Mvc;

namespace MyPersonalJournal.Controllers;

public class HomeController : Controller
{
    [Route("Home/Error")]
    public IActionResult Error()
    {
        return View();
    }
}
