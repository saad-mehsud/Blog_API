using Microsoft.AspNetCore.Mvc;

namespace Blog_API.Controllers;

public class UserController : Controller
{
    // GET
    public IActionResult Index()
    {
        return View();
    }
}