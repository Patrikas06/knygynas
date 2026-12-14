using Knygynas.Core;
using Knygynas.Core.Models;
using Knygynas.Core.Security;

namespace Knygynas.Tests;

/// <summary>Kiekvienas testas dirba su nauja laikina duomenų baze.</summary>
public sealed class ServiceTests : IDisposable
{
    private readonly string _path = Path.Combine(Path.GetTempPath(), $"knygynas-{Guid.NewGuid():N}.db");
    private readonly AppServices _services;
    private readonly User _admin;
    private readonly User _manager;
    private readonly User _customer;

    public ServiceTests()
    {
        _services = new AppServices(_path);
        _admin = _services.Auth.Login("admin", "admin123");
        _manager = _services.Auth.Login("vadyba", "vadyba123");
        _customer = _services.Auth.Login("jonas", "jonas123");
    }

    public void Dispose() => File.Delete(_path);

    private Book AnyBook() => _services.Books.Search("Metai").Single();

    private int Order(int quantity) =>
        _services.Orders.Place(_customer, new Dictionary<int, int> { [AnyBook().Id] = quantity });

    [Fact]
    public void Password_is_hashed_and_verified()
    {
        string hash = PasswordHasher.Hash("slaptas1");

        Assert.DoesNotContain("slaptas1", hash);
        Assert.True(PasswordHasher.Verify("slaptas1", hash));
        Assert.False(PasswordHasher.Verify("kitas", hash));
    }

    [Fact]
    public void Login_returns_the_class_of_the_role()
    {
        Assert.IsType<Administrator>(_admin);
        Assert.IsType<Manager>(_manager);
        Assert.IsType<Customer>(_customer);
    }

    [Fact]
    public void Login_with_wrong_password_fails() =>
        Assert.Throws<AppException>(() => _services.Auth.Login("jonas", "blogas"));

    [Fact]
    public void Registered_user_is_a_customer()
    {
        _services.Auth.Register("ona", "Ona Onaitė", "slaptas1");

        Assert.IsType<Customer>(_services.Auth.Login("ona", "slaptas1"));
    }

    [Fact]
    public void Duplicate_username_is_rejected() =>
        Assert.Throws<AppException>(() => _services.Auth.Register("JONAS", "Kitas Jonas", "slaptas1"));

    [Fact]
    public void Deactivated_user_cannot_log_in()
    {
        _services.Users.Update(_admin, _customer.Id, UserRole.Customer, false);

        Assert.Throws<AppException>(() => _services.Auth.Login("jonas", "jonas123"));
    }

    [Fact]
    public void Administrator_cannot_disable_own_account() =>
        Assert.Throws<AppException>(() => _services.Users.Update(_admin, _admin.Id, UserRole.Administrator, false));

    [Fact]
    public void Roles_limit_actions()
    {
        Assert.Throws<AccessDeniedException>(() => _services.Users.GetAll(_manager));
        Assert.Throws<AccessDeniedException>(() => _services.Books.Remove(_customer, AnyBook().Id));
        Assert.Throws<AccessDeniedException>(() => _services.Orders.GetVisible(_admin));
    }

    [Fact]
    public void Search_ignores_case_of_Lithuanian_letters() =>
        Assert.Single(_services.Books.Search("ŠKĖMA"));

    [Fact]
    public void Invalid_book_is_rejected()
    {
        var book = new Book { Title = "A", Author = "B", Isbn = "C", Price = 0, Stock = 1 };

        Assert.Throws<AppException>(() => _services.Books.Save(_manager, book));
    }

    [Fact]
    public void Order_reduces_stock_and_keeps_total()
    {
        Order(2);

        Assert.Equal(3, AnyBook().Stock);
        Assert.Equal(19.00m, _services.Orders.GetVisible(_customer).Single().Total);
    }

    [Fact]
    public void Order_exceeding_stock_changes_nothing()
    {
        Assert.Throws<AppException>(() => Order(6));

        Assert.Equal(5, AnyBook().Stock);
        Assert.Empty(_services.Orders.GetVisible(_customer));
    }

    [Fact]
    public void Cancelled_order_returns_books_to_stock()
    {
        int id = Order(2);

        _services.Orders.ChangeStatus(_customer, id, OrderStatus.Cancelled);

        Assert.Equal(5, AnyBook().Stock);
    }

    [Fact]
    public void Customer_cannot_cancel_confirmed_order()
    {
        int id = Order(1);
        _services.Orders.ChangeStatus(_manager, id, OrderStatus.Confirmed);

        Assert.Throws<AppException>(() => _services.Orders.ChangeStatus(_customer, id, OrderStatus.Cancelled));
    }

    [Fact]
    public void Completed_order_cannot_be_cancelled()
    {
        int id = Order(1);
        _services.Orders.ChangeStatus(_manager, id, OrderStatus.Confirmed);
        _services.Orders.ChangeStatus(_manager, id, OrderStatus.Completed);

        Assert.Throws<AppException>(() => _services.Orders.ChangeStatus(_manager, id, OrderStatus.Cancelled));
    }
}
