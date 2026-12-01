namespace LibraryManager.Exceptions;

public class DuplicateBookException : DomainException
{
    public DuplicateBookException(string code)
        : base($"A book with code '{code}' already exists.")
    {
    }
}
