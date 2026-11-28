namespace LibraryManager.DTOs;

public record BookDto(
    string Code,
    string Title,
    string Author,
    int Year,
    bool IsAvailable
);
