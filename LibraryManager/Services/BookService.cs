using LibraryManager.DTOs;
using LibraryManager.Exceptions;
using LibraryManager.Persistence.Entities;
using LibraryManager.Persistence.Enums;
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

    public void Add(CreateBookRequest book)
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
        ChangeStatus(code, from: BookStatus.Available, to: BookStatus.Borrowed);
    }

    public void Return(string code)
    {
        ChangeStatus(code, from: BookStatus.Borrowed, to: BookStatus.Available);
    }

    public IReadOnlyList<BookModel> GetAllBooks()
    {
        return _books.Values
            .OrderBy(b => b.Code, StringComparer.Ordinal)
            .Select(MapToModel)
            .ToList();
    }

    public IReadOnlyList<BookModel> Search(string query)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(query);

        return _books.Values
            .Where(b =>
                b.Title.Contains(query, StringComparison.OrdinalIgnoreCase)
                || b.Author.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderBy(b => b.Code, StringComparer.Ordinal)
            .Select(MapToModel)
            .ToList();
    }

    private Book FindBook(string code)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);

        if (!_books.TryGetValue(code.Trim(), out var book))
        {
            throw new NotFoundException($"Book with code '{code}' was not found.");
        }

        return book;
    }

    private void ChangeStatus(string code, BookStatus from, BookStatus to)
    {
        var book = FindBook(code);

        if (book.Status != from)
        {
            throw new InvalidBookStatusException(book.Code, book.Status, from);
        }

        book.Status = to;
        SaveOrRollback(() => book.Status = from);
    }

    private static BookModel MapToModel(Book book)
    {
        return new BookModel(
            book.Code,
            book.Title,
            book.Author,
            book.Year,
            book.Status);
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
