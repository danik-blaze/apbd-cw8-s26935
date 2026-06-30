using Microsoft.AspNetCore.Mvc;
using BibliotekaMVC.Services;

namespace BibliotekaMVC.Controllers;

public class AuthorsController : Controller
{
    private readonly IAuthorService _authorService;

    public AuthorsController(IAuthorService authorService)
    {
        _authorService = authorService;
    }

    public async Task<IActionResult> Index()
    {
        var authors = await _authorService.GetAllAuthorsAsync();
        return View(authors);
    }
}
