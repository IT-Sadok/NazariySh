namespace LibraryManager.Persistence.Enums;

public static class BookStatusExtensions
{
    public static string ToDisplayName(this BookStatus status)
    {
        return status switch
        {
            BookStatus.Available => "available",
            BookStatus.Borrowed => "borrowed",
            _ => throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown book status.")
        };
    }
}
