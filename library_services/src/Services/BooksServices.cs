using library_services.src.Context;
using library_services.src.Interface;
using library_services.src.Models;
using Microsoft.EntityFrameworkCore;

namespace library_services.src.Services;

public class BooksServices(BookContext context) : IBooksServices
{
    public async Task<List<Book>> Listbooks()
    {
        var responseBook =
            await context.Books.ToListAsync() ?? throw new ArgumentException("Not books here... ");

        return responseBook;
    }
}
