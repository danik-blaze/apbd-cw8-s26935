using BibliotekaMVC.Models;

namespace BibliotekaMVC.Services;

public interface IBorrowingService
{
    Task<CreateBorrowingViewModel?> GetCreateViewModelAsync(int bookId);
    Task CreateBorrowingAsync(CreateBorrowingViewModel model);
}
