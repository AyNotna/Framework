using Microsoft.AspNetCore.Mvc;
using ComicCollection.Models;
using ComicCollection.Storage;
using ComicCollection.Validators;

namespace ComicCollection.Controllers;

[ApiController]
[Route("api/items")]
public class ComicsController : ControllerBase
{
    private readonly IComicStorage _storage;

    public ComicsController(IComicStorage storage)
    {
        _storage = storage;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var items = _storage.GetAll();
        return Ok(items);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var item = _storage.GetById(id);
        if (item == null)
        {
            return NotFound(new ErrorResponse
            {
                ErrorCode = "NOT_FOUND",
                Message = $"Comic book with id {id} not found",
                RequestId = HttpContext.TraceIdentifier
            });
        }
        return Ok(item);
    }

    [HttpPost]
    public IActionResult Create([FromBody] CreateComicBookDto dto)
    {
        var errors = ComicBookValidator.Validate(dto);
        if (errors.Any())
        {
            return BadRequest(new ErrorResponse
            {
                ErrorCode = "VALIDATION_ERROR",
                Message = string.Join("; ", errors),
                RequestId = HttpContext.TraceIdentifier
            });
        }

        var created = _storage.Add(dto);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}