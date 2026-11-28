namespace LibraryManager.Models;

public class Book
{
    public string Code { get; set; } = null!;

    public string Title { get; set; } = null!;

    public string Author { get; set; } = null!;

    public int Year { get; set; }

    public bool IsAvailable { get; set; } = true;
}
