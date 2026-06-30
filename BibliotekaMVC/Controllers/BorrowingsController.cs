using Microsoft.AspNetCore.Mvc;
using BibliotekaMVC.Models;
using BibliotekaMVC.Services;

namespace BibliotekaMVC.Controllers;

public class BorrowingsController : Controller
{
    private readonly IBorrowingService _borrowingService;

    public BorrowingsController(IBorrowingService borrowingService)
    {
        _borrowingService = borrowingService;
    }

    public async Task<IActionResult> Create(int bookId)
    {
        var vm = await _borrowingService.GetCreateViewModelAsync(bookId);
        if (vm == null) return NotFound();
        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateBorrowingViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _borrowingService.CreateBorrowingAsync(model);
        return RedirectToAction("Details", "Books", new { id = model.BookId });
    }
}
