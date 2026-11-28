namespace LibraryManager.Exceptions;

public class BookNotFoundException : DomainException
{
    public BookNotFoundException(string code)
        : base($"Book with code '{code}' was not found.")
    {
    }
}
