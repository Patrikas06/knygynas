using Knygynas.Core.Data;
using Knygynas.Core.Services;

namespace Knygynas.Core;

/// <summary>Vienoje vietoje sukuria ir sujungia sistemos paslaugas.</summary>
public sealed class AppServices
{
    public AuthService Auth { get; }
    public UserService Users { get; }
    public BookService Books { get; }
    public OrderService Orders { get; }

    public AppServices(string databasePath)
    {
        var database = new Database(databasePath);
        database.Initialize();

        var users = new UserRepository(database);
        Auth = new AuthService(users);
        Users = new UserService(users, Auth);
        Books = new BookService(new BookRepository(database));
        Orders = new OrderService(new OrderRepository(database));
    }
}
