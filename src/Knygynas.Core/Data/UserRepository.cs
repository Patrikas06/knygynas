using Knygynas.Core.Models;
using Microsoft.Data.Sqlite;

namespace Knygynas.Core.Data;

/// <summary>Naudotojų lentelės užklausos.</summary>
public sealed class UserRepository
{
    private const int ConstraintError = 19;
    private readonly Database _database;

    public UserRepository(Database database) => _database = database;

    /// <summary>Visi naudotojai pagal prisijungimo vardą.</summary>
    public List<User> GetAll()
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT id, username, full_name, role, is_active FROM users ORDER BY username";

        var users = new List<User>();
        using var reader = command.ExecuteReader();
        while (reader.Read())
            users.Add(Map(reader));
        return users;
    }

    /// <summary>Randa naudotoją ir jo slaptažodžio santrauką.</summary>
    public (User User, string PasswordHash)? FindByUsername(string username)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT id, username, full_name, role, is_active, password_hash FROM users WHERE username = $username";
        command.Parameters.AddWithValue("$username", username);

        using var reader = command.ExecuteReader();
        return reader.Read() ? (Map(reader), reader.GetString(5)) : null;
    }

    /// <summary>Įrašo naują naudotoją ir grąžina jo numerį.</summary>
    public int Add(string username, string fullName, string passwordHash, UserRole role)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO users (username, full_name, password_hash, role)
            VALUES ($username, $name, $hash, $role)
            RETURNING id
            """;
        command.Parameters.AddWithValue("$username", username);
        command.Parameters.AddWithValue("$name", fullName);
        command.Parameters.AddWithValue("$hash", passwordHash);
        command.Parameters.AddWithValue("$role", role.ToString());

        try
        {
            return Convert.ToInt32(command.ExecuteScalar());
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == ConstraintError)
        {
            throw new AppException("Toks prisijungimo vardas jau užimtas.");
        }
    }

    /// <summary>Pakeičia naudotojo rolę ir aktyvumą.</summary>
    public void Update(int id, UserRole role, bool isActive)
    {
        using var connection = _database.Open();
        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE users SET role = $role, is_active = $active WHERE id = $id";
        command.Parameters.AddWithValue("$role", role.ToString());
        command.Parameters.AddWithValue("$active", isActive);
        command.Parameters.AddWithValue("$id", id);
        if (command.ExecuteNonQuery() == 0)
            throw new AppException("Naudotojas nerastas.");
    }

    private static User Map(SqliteDataReader reader) => User.Create(
        Enum.Parse<UserRole>(reader.GetString(3)),
        reader.GetInt32(0),
        reader.GetString(1),
        reader.GetString(2),
        reader.GetBoolean(4));
}
