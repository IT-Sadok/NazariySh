namespace LibraryManager.DTOs;

public record CreateBookDto(
    string Code,
    string Title,
    string Author,
    int Year
);
