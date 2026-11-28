using LibraryManager.Models;

namespace LibraryManager.Persistence.Repositories;

public interface IBookRepository
{
    void Save(IEnumerable<Book> books);

    IReadOnlyList<Book> GetAllBooks();
}
