using LibraryManager.DTOs;

namespace LibraryManager.Services;

public interface IBookService
{
    void Add(CreateBookDto book);

    void Remove(string code);

    void Borrow(string code);

    void Return(string code);

    IReadOnlyList<BookDto> Search(string query);

    IReadOnlyList<BookDto> GetAllBooks();
}
