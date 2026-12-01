using LibraryManager.DTOs;
using LibraryManager.Exceptions;
using LibraryManager.Persistence.Enums;
using LibraryManager.Services;

namespace LibraryManager.UI;

public class ConsoleMenu
{
    private readonly IBookService _bookService;

    public ConsoleMenu(IBookService bookService)
    {
        _bookService = bookService;
    }

    public void Run()
    {
        try
        {
            RunLoop();
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
        }
    }

    private void RunLoop()
    {
        var actions = new Dictionary<string, (string Title, Action Run)>
        {
            ["1"] = ("Add book", Add),
            ["2"] = ("Remove book", Remove),
            ["3"] = ("Search (author/title)", Search),
            ["4"] = ("Show all books", ShowAll),
            ["5"] = ("Borrow book", BorrowBook),
            ["6"] = ("Return book", ReturnBook),
        };

        while (true)
        {
            Console.WriteLine("Library Manager");
            Console.WriteLine("---------------");

            foreach (var (key, (title, _)) in actions)
            {
                Console.WriteLine($"{key}. {title}");
            }

            Console.WriteLine("0. Exit");
            Console.WriteLine();

            var choice = AskInput("Select an option: ");
            Console.WriteLine();

            if (choice == "0")
            {
                return;
            }

            if (!actions.TryGetValue(choice, out var action))
            {
                Console.WriteLine("Invalid option.");
                Console.WriteLine();

                continue;
            }

            try
            {
                action.Run();
                Console.WriteLine();
            }
            catch (DomainException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                Console.WriteLine();
            }
        }
    }

    private void Add()
    {
        var code = AskInput("Code: ");
        var title = AskInput("Title: ");
        var author = AskInput("Author: ");
        var year = AskIntInput("Year: ");

        _bookService.Add(new CreateBookRequest(code, title, author, year));
        Console.WriteLine("Book added successfully.");
    }

    private void Remove()
    {
        var code = AskInput("Code: ");

        _bookService.Remove(code);
        Console.WriteLine("Book removed successfully.");
    }

    private void BorrowBook()
    {
        var code = AskInput("Code: ");

        _bookService.Borrow(code);
        Console.WriteLine("Book borrowed successfully.");
    }

    private void ReturnBook()
    {
        var code = AskInput("Code: ");

        _bookService.Return(code);
        Console.WriteLine("Book returned successfully.");
    }

    private void Search()
    {
        var query = AskInput("Search: ");

        Print(_bookService.Search(query));
    }

    private void ShowAll()
    {
        Print(_bookService.GetAllBooks());
    }

    private static void Print(IReadOnlyList<BookModel> books)
    {
        if (books.Count == 0)
        {
            Console.WriteLine("No books found.");
            return;
        }

        foreach (var b in books)
        {
            var status = b.Status.ToDisplayName();
            Console.WriteLine($"[{b.Code}] {b.Title} - {b.Author}, {b.Year} ({status})");
        }

        var borrowedCount = books.Count(b => b.Status == BookStatus.Borrowed);
        Console.WriteLine($"Total: {books.Count}, borrowed: {borrowedCount}");
    }

    private static int AskIntInput(string prompt)
    {
        while (true)
        {
            var input = AskInput(prompt);
            if (int.TryParse(input, out var value))
            {
                return value;
            }

            Console.WriteLine("Invalid number.");
        }
    }

    private static string AskInput(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);

            var line = Console.ReadLine() ?? throw new EndOfStreamException();
            var value = line.Trim();
            if (value.Length > 0)
            {
                return value;
            }

            Console.WriteLine("Input cannot be empty.");
        }
    }
}
