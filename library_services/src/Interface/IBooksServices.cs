using System;
using library_services.src.Models;

namespace library_services.src.Interface;

public interface IBooksServices
{
    Task<List<Book>> Listbooks();
}
