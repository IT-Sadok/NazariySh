using LibraryManager.DTOs;
using LibraryManager.Exceptions;
using LibraryManager.Models;
using LibraryManager.Persistence.Repositories;

namespace LibraryManager.Services;

public class BookService : IBookService
{
    private readonly Dictionary<string, Book> _books;

    private readonly IBookRepository _bookRepository;

    public BookService(IBookRepository bookRepository)
    {
        _bookRepository = bookRepository;
        _books = _bookRepository.GetAllBooks()
            .GroupBy(b => b.Code)
            .ToDictionary(g => g.Key, g => g.First());
    }

    public void Add(CreateBookDto book)
    {
        ArgumentNullException.ThrowIfNull(book);

        var newBook = new Book
        {
            Code = book.Code,
            Title = book.Title,
            Author = book.Author,
            Year = book.Year
        };

        if (_books.ContainsKey(book.Code))
        {
            throw new DuplicateBookException(book.Code);
        }

        _books.Add(book.Code, newBook);
        SaveOrRollback(() => _books.Remove(book.Code));
    }

    public void Remove(string code)
    {
        var book = FindBook(code);

        _books.Remove(book.Code);
        SaveOrRollback(() => _books.Add(book.Code, book));
    }

    public void Borrow(string code)
    {
        UpdateAvailability(code, isAvailable: false);
    }

    public void Return(string code)
    {
        UpdateAvailability(code, isAvailable: true);
    }

    public IReadOnlyList<BookDto> GetAllBooks()
    {
        return _books.Values
            .OrderBy(b => b.Code, StringComparer.Ordinal)
            .Select(MapToDto)
            .ToList();
    }

    public IReadOnlyList<BookDto> Search(string query)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);

        return _books.Values
            .Where(b =>
                b.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                || b.Author.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderBy(b => b.Code, StringComparer.Ordinal)
            .Select(MapToDto)
            .ToList();
    }

    private Book FindBook(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        if (!_books.TryGetValue(code.Trim(), out var book))
        {
            throw new BookNotFoundException(code);
        }

        return book;
    }

    private void UpdateAvailability(string code, bool isAvailable)
    {
        var book = FindBook(code);

        if (book.IsAvailable == isAvailable)
        {
            throw new InvalidBookStatusException(book.Code, isAvailable);
        }

        book.IsAvailable = isAvailable;
        SaveOrRollback(() => book.IsAvailable = !isAvailable);
    }

    private static BookDto MapToDto(Book book)
    {
        return new BookDto(
            book.Code,
            book.Title,
            book.Author,
            book.Year,
            book.IsAvailable);
    }

    private void SaveOrRollback(Action rollback)
    {
        try
        {
            _bookRepository.Save(_books.Values);
        }
        catch
        {
            rollback();
            throw;
        }
    }
}
