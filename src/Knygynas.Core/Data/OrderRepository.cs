using System.Globalization;
using Knygynas.Core.Models;
using Microsoft.Data.Sqlite;

namespace Knygynas.Core.Data;

/// <summary>Užsakymų užklausos. Likučiai keičiami toje pačioje transakcijoje.</summary>
public sealed class OrderRepository
{
    private readonly Database _database;

    public OrderRepository(Database database) => _database = database;

    /// <summary>Sukuria užsakymą ir sumažina likučius; nepavykus viskas atšaukiama.</summary>
    public int Create(int userId, IReadOnlyDictionary<int, int> quantities)
    {
        using var connection = _database.Open();
        using var transaction = connection.BeginTransaction();

        using var insertOrder = Command(connection,
            "INSERT INTO orders (user_id, created_at, status) VALUES ($user, $created, $status) RETURNING id",
            ("$user", userId),
            ("$created", DateTime.Now.ToString("s", CultureInfo.InvariantCulture)),
            ("$status", OrderStatus.New.ToString()));
        int orderId = Convert.ToInt32(insertOrder.ExecuteScalar());

        foreach (var (bookId, quantity) in quantities)
        {
            using var reserve = Command(connection,
                "UPDATE books SET stock = stock - $qty WHERE id = $book AND is_active = 1 AND stock >= $qty",
                ("$qty", quantity), ("$book", bookId));
            if (reserve.ExecuteNonQuery() == 0)
                throw new AppException("Nepakanka knygų sandėlyje arba knyga nebeparduodama.");

            using var insertItem = Command(connection,
                """
                INSERT INTO order_items (order_id, book_id, quantity, unit_price_cents)
                SELECT $order, id, $qty, price_cents FROM books WHERE id = $book
                """,
                ("$order", orderId), ("$qty", quantity), ("$book", bookId));
            insertItem.ExecuteNonQuery();
        }

        transaction.Commit();
        return orderId;
    }

    /// <summary>Visi užsakymai arba tik nurodyto naudotojo, naujausi pirmiausia.</summary>
    public List<Order> GetAll(int? userId = null)
    {
        using var connection = _database.Open();
        using var command = Command(connection,
            """
            SELECT o.id, o.user_id, u.full_name, o.created_at, o.status,
                   i.book_id, b.title, i.quantity, i.unit_price_cents
            FROM orders o
            JOIN users u ON u.id = o.user_id
            JOIN order_items i ON i.order_id = o.id
            JOIN books b ON b.id = i.book_id
            WHERE $user IS NULL OR o.user_id = $user
            ORDER BY o.id DESC, b.title
            """,
            ("$user", (object?)userId ?? DBNull.Value));

        var orders = new List<Order>();
        List<OrderItem> items = [];
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            if (orders.Count == 0 || orders[^1].Id != reader.GetInt32(0))
            {
                items = [];
                orders.Add(new Order
                {
                    Id = reader.GetInt32(0),
                    UserId = reader.GetInt32(1),
                    CustomerName = reader.GetString(2),
                    CreatedAt = DateTime.Parse(reader.GetString(3), CultureInfo.InvariantCulture),
                    Status = Enum.Parse<OrderStatus>(reader.GetString(4)),
                    Items = items
                });
            }

            items.Add(new OrderItem(
                reader.GetInt32(5), reader.GetString(6), reader.GetInt32(7), reader.GetInt64(8) / 100m));
        }

        return orders;
    }

    /// <summary>Keičia būseną; atšaukus užsakymą knygos grąžinamos į sandėlį.</summary>
    public void ChangeStatus(int orderId, OrderStatus from, OrderStatus to)
    {
        using var connection = _database.Open();
        using var transaction = connection.BeginTransaction();

        using var update = Command(connection,
            "UPDATE orders SET status = $to WHERE id = $id AND status = $from",
            ("$to", to.ToString()), ("$id", orderId), ("$from", from.ToString()));
        if (update.ExecuteNonQuery() == 0)
            throw new AppException("Užsakymo būsena jau pasikeitė. Atnaujinkite sąrašą.");

        if (to == OrderStatus.Cancelled)
        {
            using var restock = Command(connection,
                """
                UPDATE books SET stock = stock +
                    (SELECT quantity FROM order_items WHERE order_id = $id AND book_id = books.id)
                WHERE id IN (SELECT book_id FROM order_items WHERE order_id = $id)
                """,
                ("$id", orderId));
            restock.ExecuteNonQuery();
        }

        transaction.Commit();
    }

    private static SqliteCommand Command(SqliteConnection connection, string sql, params (string Name, object Value)[] parameters)
    {
        var command = connection.CreateCommand();
        command.CommandText = sql;
        foreach (var (name, value) in parameters)
            command.Parameters.AddWithValue(name, value);
        return command;
    }
}
