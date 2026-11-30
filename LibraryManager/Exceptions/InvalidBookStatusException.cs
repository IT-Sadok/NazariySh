using LibraryManager.Persistence.Enums;

namespace LibraryManager.Exceptions;

public class InvalidBookStatusException : DomainException
{
    public InvalidBookStatusException(string code, BookStatus currentStatus, BookStatus requiredStatus)
        : base($"Book '{code}' is {currentStatus.ToDisplayName()}, "
            + $"but it must be {requiredStatus.ToDisplayName()} for this operation.")
    {
    }
}
