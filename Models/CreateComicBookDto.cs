namespace ComicCollection.Models;

public class CreateComicBookDto
{
    public string Title { get; set; } = string.Empty;
    public int Year { get; set; }
    public decimal Price { get; set; }
}