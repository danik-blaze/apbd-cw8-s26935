using Microsoft.AspNetCore.Mvc;

namespace BibliotekaMVC.Controllers;

public class HomeController : Controller
{
    public IActionResult Index() => RedirectToAction("Index", "Books");
}
