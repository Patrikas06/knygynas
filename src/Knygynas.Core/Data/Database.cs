using Knygynas.Core.Models;
using Knygynas.Core.Security;
using Microsoft.Data.Sqlite;

namespace Knygynas.Core.Data;

/// <summary>SQLite duomenų bazės prisijungimas, schema ir pradiniai duomenys.</summary>
public sealed class Database
{
    private readonly string _connectionString;

    public Database(string path)
    {
        _connectionString = new SqliteConnectionStringBuilder
        {
            DataSource = path,
            ForeignKeys = true,
            Pooling = false
        }.ToString();
    }

    /// <summary>Atidaro naują prisijungimą; kviečiantysis jį uždaro.</summary>
    public SqliteConnection Open()
    {
        var connection = new SqliteConnection(_connectionString);
        connection.Open();
        return connection;
    }

    /// <summary>Sukuria lenteles ir, jei bazė tuščia, įrašo demonstracinius duomenis.</summary>
    public void Initialize()
    {
        using var connection = Open();
        using var transaction = connection.BeginTransaction();

        using (var schema = connection.CreateCommand())
        {
            schema.CommandText = ReadSchema();
            schema.ExecuteNonQuery();
        }

        using var count = connection.CreateCommand();
        count.CommandText = "SELECT COUNT(*) FROM users";
        if ((long)count.ExecuteScalar()! == 0)
            Seed(connection);

        transaction.Commit();
    }

    private static string ReadSchema()
    {
        using var stream = typeof(Database).Assembly.GetManifestResourceStream("schema.sql")!;
        using var reader = new StreamReader(stream);
        return reader.ReadToEnd();
    }

    // Demonstracinės paskyros ir knygos (tik bandymams).
    private static void Seed(SqliteConnection connection)
    {
        AddUser(connection, "admin", "Sistemos administratorius", "admin123", UserRole.Administrator);
        AddUser(connection, "vadyba", "Knygyno vadybininkas", "vadyba123", UserRole.Manager);
        AddUser(connection, "jonas", "Jonas Jonaitis", "jonas123", UserRole.Customer);

        AddBook(connection, "Altorių šešėly", "Vincas Mykolaitis-Putinas", "DEMO-0001", 1299, 10);
        AddBook(connection, "Dievų miškas", "Balys Sruoga", "DEMO-0002", 1150, 8);
        AddBook(connection, "Metai", "Kristijonas Donelaitis", "DEMO-0003", 950, 5);
        AddBook(connection, "Balta drobulė", "Antanas Škėma", "DEMO-0004", 1099, 3);
        AddBook(connection, "Anykščių šilelis", "Antanas Baranauskas", "DEMO-0005", 699, 0);
    }

    private static void AddUser(SqliteConnection connection, string username, string fullName, string password, UserRole role)
    {
        using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO users (username, full_name, password_hash, role) VALUES ($username, $name, $hash, $role)";
        command.Parameters.AddWithValue("$username", username);
        command.Parameters.AddWithValue("$name", fullName);
        command.Parameters.AddWithValue("$hash", PasswordHasher.Hash(password));
        command.Parameters.AddWithValue("$role", role.ToString());
        command.ExecuteNonQuery();
    }

    private static void AddBook(SqliteConnection connection, string title, string author, string isbn, long cents, int stock)
    {
        using var command = connection.CreateCommand();
        command.CommandText =
            "INSERT INTO books (title, author, isbn, price_cents, stock) VALUES ($title, $author, $isbn, $price, $stock)";
        command.Parameters.AddWithValue("$title", title);
        command.Parameters.AddWithValue("$author", author);
        command.Parameters.AddWithValue("$isbn", isbn);
        command.Parameters.AddWithValue("$price", cents);
        command.Parameters.AddWithValue("$stock", stock);
        command.ExecuteNonQuery();
    }
}
