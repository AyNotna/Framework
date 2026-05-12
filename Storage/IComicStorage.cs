using ComicCollection.Models;

namespace ComicCollection.Storage;

public interface IComicStorage
{
    IEnumerable<ComicBook> GetAll();
    ComicBook? GetById(int id);
    ComicBook Add(CreateComicBookDto dto);
}
