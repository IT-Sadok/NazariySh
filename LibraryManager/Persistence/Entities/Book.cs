using LibraryManager.Persistence.Enums;

namespace LibraryManager.Persistence.Entities;

public class Book
{
    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public int Year { get; set; }

    public BookStatus Status { get; set; } = BookStatus.Available;
}
