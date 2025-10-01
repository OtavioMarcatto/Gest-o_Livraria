using System;

namespace library_services.src.Models;

public class Book
{
    public Guid Id { get; set; }
    public required string Name { get; set; }
    public string? Title { get; set; }
    public string? Author { get; set; }
    public string? GenderName { get; set; }
    public required double Price { get; set; }
    public int? Quantity { get; set; }
    public GenderTypes? Gender { get; set; }
}
