using LibraryManager.Persistence.Enums;

namespace LibraryManager.DTOs;

public record BookModel(
    string Code,
    string Title,
    string Author,
    int Year,
    BookStatus Status
);
