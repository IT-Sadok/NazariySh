namespace LibraryManager.DTOs;

public record CreateBookRequest(
    string Code,
    string Title,
    string Author,
    int Year
);
