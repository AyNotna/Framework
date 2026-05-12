using System.Collections.Concurrent;
using ComicCollection.Models;

namespace ComicCollection.Storage;

public class InMemoryComicStorage : IComicStorage
{
    private readonly ConcurrentDictionary<int, ComicBook> _storage = new();
    private int _nextId = 1;

    public IEnumerable<ComicBook> GetAll() => _storage.Values.OrderBy(c => c.Id);

    public ComicBook? GetById(int id) => _storage.TryGetValue(id, out var book) ? book : null;

    public ComicBook Add(CreateComicBookDto dto)
    {
        var id = Interlocked.Increment(ref _nextId);
        var book = new ComicBook
        {
            Id = id,
            Title = dto.Title,
            Year = dto.Year,
            Price = dto.Price
        };
        _storage.TryAdd(id, book);
        return book;
    }
}