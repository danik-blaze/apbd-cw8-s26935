using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using BibliotekaMVC.Models;
using BibliotekaMVC.Services;

namespace BibliotekaMVC.Controllers;

public class BooksController : Controller
{
    private readonly IBookService _bookService;

    public BooksController(IBookService bookService)
    {
        _bookService = bookService;
    }

    public async Task<IActionResult> Index()
    {
        var books = await _bookService.GetAllBooksAsync();
        return View(books);
    }

    public async Task<IActionResult> Create()
    {
        var authors = await _bookService.GetAllAuthorsAsync();
        var model = new CreateBookViewModel
        {
            Authors = authors.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = a.FullName
            }).ToList()
        };
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBookViewModel model)
    {
        if (!ModelState.IsValid)
        {
            var authors = await _bookService.GetAllAuthorsAsync();
            model.Authors = authors.Select(a => new SelectListItem
            {
                Value = a.Id.ToString(),
                Text = a.FullName
            }).ToList();
            return View(model);
        }

        await _bookService.CreateBookAsync(model);
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Details(int id)
    {
        var vm = await _bookService.GetBookDetailsAsync(id);
        if (vm == null) return NotFound();
        return View(vm);
    }
}
