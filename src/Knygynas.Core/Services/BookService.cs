using Knygynas.Core.Data;
using Knygynas.Core.Models;

namespace Knygynas.Core.Services;

/// <summary>Knygų katalogas; keisti jį gali tik vadybininkas.</summary>
public sealed class BookService
{
    private readonly BookRepository _books;

    public BookService(BookRepository books) => _books = books;

    /// <summary>Paieška kataloge (leidžiama visoms rolėms).</summary>
    public List<Book> Search(string text) => _books.Search(text);

    /// <summary>Patikrina duomenis ir išsaugo knygą.</summary>
    public void Save(User actor, Book book)
    {
        Require(actor);
        if (string.IsNullOrWhiteSpace(book.Title) || string.IsNullOrWhiteSpace(book.Author) ||
            string.IsNullOrWhiteSpace(book.Isbn))
            throw new AppException("Užpildykite pavadinimą, autorių ir ISBN.");
        if (book.Price <= 0)
            throw new AppException("Kaina turi būti didesnė už nulį.");
        if (book.Stock < 0)
            throw new AppException("Likutis negali būti neigiamas.");

        _books.Save(book);
    }

    /// <summary>Pašalina knygą iš katalogo.</summary>
    public void Remove(User actor, int bookId)
    {
        Require(actor);
        _books.Deactivate(bookId);
    }

    private static void Require(User actor)
    {
        if (actor.Role != UserRole.Manager)
            throw new AccessDeniedException();
    }
}
