using LibraryManager.Persistence.Repositories;
using LibraryManager.Services;
using LibraryManager.UI;

var path = Path.Combine(AppContext.BaseDirectory, "data", "books.json");

var bookRepository = new JsonBookRepository(path);
var bookService = new BookService(bookRepository);

new ConsoleMenu(bookService).Run();