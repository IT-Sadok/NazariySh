using LibraryManager.DTOs;

namespace LibraryManager.Services;

public interface IBookService
{
    void Add(CreateBookRequest book);

    void Remove(string code);

    void Borrow(string code);

    void Return(string code);

    IReadOnlyList<BookModel> Search(string query);

    IReadOnlyList<BookModel> GetAllBooks();
}
