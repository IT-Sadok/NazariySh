using LibraryManager.Persistence.Entities;
using System.Text.Json;

namespace LibraryManager.Persistence.Repositories;

public class JsonBookRepository : IBookRepository
{
    private static readonly JsonSerializerOptions _jsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;

    public JsonBookRepository(string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        _filePath = Path.GetFullPath(filePath);

        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
    }

    public void Save(IEnumerable<Book> books)
    {
        var json = JsonSerializer.Serialize(books.OrderBy(b => b.Code), _jsonOptions);

        File.WriteAllText(_filePath, json);
    }

    public IReadOnlyList<Book> GetAllBooks()
    {
        if (!File.Exists(_filePath))
        {
            return [];
        }

        var json = File.ReadAllText(_filePath);

        return JsonSerializer.Deserialize<List<Book>>(json, _jsonOptions) ?? [];
    }
}
