using library_services.src.Interface;
using Microsoft.AspNetCore.Mvc;

namespace library_services.src.Controller;

[ApiController]
[Route("[controller]")]
public class BookController(IBooksServices booksServices) : ControllerBase
{
    [HttpGet("books")]
    public async Task<IActionResult> GetAllBooks()
    {
        var books = await booksServices.Listbooks();

        return Ok(books);
    }
}
