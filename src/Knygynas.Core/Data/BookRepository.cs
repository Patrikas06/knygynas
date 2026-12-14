using Knygynas.Core.Models;
using Microsoft.Data.Sqlite;

namespace Knygynas.Core.Data;

/// <summary>Knygų lentelės užklausos.</summary>
public sealed class BookRepository
{
    private const int ConstraintError = 19;
    private readonly Database _database;

    public BookRepository(Database database) => _database = database;

    /// <summary>Aktyvios knygos, kurių pavadinime, autoriuje ar ISBN yra paieškos tekstas.</summary>
    public List<Book> Search(string text)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, title, author, isbn, price_cents, stock FROM books WHERE is_active = 1";

        using var reader = command.ExecuteReader();
        var books = new List<Book>();
        while (reader.Read())
        {
            books.Add(new Book
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Author = reader.GetString(2),
                Isbn = reader.GetString(3),
                Price = reader.GetInt64(4) / 100m,
                Stock = reader.GetInt32(5)
            });
        }

        // Filtruojama C# pusėje, nes SQLite LIKE neskiria lietuviškų didžiųjų ir mažųjų raidžių.
        string query = text.Trim();
        return books
            .Where(b => b.Title.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                     || b.Author.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                     || b.Isbn.Contains(query, StringComparison.OrdinalIgnoreCase))
            .OrderBy(b => b.Title, StringComparer.CurrentCulture)
            .ToList();
    }

    /// <summary>Įrašo naują knygą (kai Id = 0) arba atnaujina esamą.</summary>
    public void Save(Book book)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = book.Id == 0
            ? "INSERT INTO books (title, author, isbn, price_cents, stock) VALUES ($title, $author, $isbn, $price, $stock)"
            : """
              UPDATE books SET title = $title, author = $author, isbn = $isbn, price_cents = $price, stock = $stock
              WHERE id = $id AND is_active = 1
              """;
        command.Parameters.AddWithValue("$id", book.Id);
        command.Parameters.AddWithValue("$title", book.Title);
        command.Parameters.AddWithValue("$author", book.Author);
        command.Parameters.AddWithValue("$isbn", book.Isbn);
        command.Parameters.AddWithValue("$price", (long)Math.Round(book.Price * 100));
        command.Parameters.AddWithValue("$stock", book.Stock);

        try
        {
            if (command.ExecuteNonQuery() == 0)
                throw new AppException("Knyga nerasta.");
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ConstraintError)
        {
            throw new AppException("Knyga su tokiu ISBN jau yra (galbūt pašalinta iš katalogo).");
        }
    }

    /// <summary>Pašalina knygą iš katalogo; įrašas lieka dėl senų užsakymų.</summary>
    public void Deactivate(int id)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE books SET is_active = 0 WHERE id = $id";
        command.Parameters.AddWithValue("$id", id);
        if (command.ExecuteNonQuery() == 0)
            throw new AppException("Knyga nerasta.");
    }
}
