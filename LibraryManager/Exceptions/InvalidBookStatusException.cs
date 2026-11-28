namespace LibraryManager.Exceptions;

public class InvalidBookStatusException : DomainException
{
    public InvalidBookStatusException(string code, bool isAvailable)
        : base($"Book '{code}' is already {(isAvailable ? "available" : "borrowed")}.")
    {
    }
}
