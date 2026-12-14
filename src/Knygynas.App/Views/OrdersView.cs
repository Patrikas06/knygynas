using Knygynas.Core;
using Knygynas.Core.Models;

namespace Knygynas.App.Views;

/// <summary>Užsakymų sąrašas; veiksmai priklauso nuo rolės.</summary>
internal sealed class OrdersView : TabView
{
    private readonly AppServices _services;
    private readonly User _user;
    private readonly DataGridView _orders = Ui.Grid(
        ("Nr.", 6), ("Data", 16), ("Pirkėjas", 18), ("Knygos", 38), ("Suma, €", 10), ("Būsena", 12));

    public OrdersView(AppServices services, User user)
    {
        _services = services;
        _user = user;

        var actions = Ui.Bar(DockStyle.Bottom, Ui.Button("Atnaujinti", Reload));
        if (user.Role == UserRole.Manager)
        {
            actions.Controls.Add(Ui.Button("Patvirtinti", () => Change(OrderStatus.Confirmed)));
            actions.Controls.Add(Ui.Button("Įvykdyti", () => Change(OrderStatus.Completed)));
        }
        actions.Controls.Add(Ui.Button("Atšaukti užsakymą", () => Change(OrderStatus.Cancelled)));

        Controls.Add(_orders);
        Controls.Add(actions);
    }

    public override void Reload() =>
        Ui.Fill(_orders, _services.Orders.GetVisible(_user), o => new object[]
        {
            o.Id,
            o.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
            o.CustomerName,
            string.Join(", ", o.Items.Select(i => $"{i.Title} ×{i.Quantity}")),
            o.Total.ToString("0.00"),
            o.StatusName
        });

    private void Change(OrderStatus status)
    {
        Order order = Ui.Selected<Order>(_orders);
        if (status == OrderStatus.Cancelled && !Ui.Confirm($"Atšaukti užsakymą Nr. {order.Id}?")) return;

        _services.Orders.ChangeStatus(_user, order.Id, status);
        Reload();
    }
}
