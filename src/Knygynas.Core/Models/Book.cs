namespace Knygynas.Core.Models;

/// <summary>Knyga kataloge.</summary>
public sealed class Book
{
    public int Id { get; init; }
    public required string Title { get; init; }
    public required string Author { get; init; }
    public required string Isbn { get; init; }
    public decimal Price { get; init; }
    public int Stock { get; init; }
}
