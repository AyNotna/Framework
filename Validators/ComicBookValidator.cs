using ComicCollection.Models;

namespace ComicCollection.Validators;

public static class ComicBookValidator
{
    public static List<string> Validate(CreateComicBookDto dto)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(dto.Title))
            errors.Add("Title is required");
        else if (dto.Title.Length > 100)
            errors.Add("Title must not exceed 100 characters");

        if (dto.Year < 1900)
            errors.Add("Year must be >= 1900");
        else if (dto.Year > DateTime.UtcNow.Year)
            errors.Add($"Year must be <= {DateTime.UtcNow.Year}");

        if (dto.Price < 0)
            errors.Add("Price must be non-negative");

        return errors;
    }
}