using Knygynas.Core;
using Knygynas.Core.Models;

namespace Knygynas.App.Views;

/// <summary>Vartotojo katalogas: paieška, krepšelis, užsakymas.</summary>
internal sealed class CatalogView : TabView
{
    private readonly AppServices _services;
    private readonly User _user;
    private readonly TextBox _search = new() { Width = 250 };
    private readonly NumericUpDown _quantity = new() { Minimum = 1, Maximum = 100, Width = 60 };
    private readonly DataGridView _books = Ui.Grid(("Pavadinimas", 35), ("Autorius", 30), ("Kaina, €", 10), ("Likutis", 10));
    private readonly DataGridView _cart = Ui.Grid(("Krepšelis", 50), ("Kiekis", 10), ("Suma, €", 15));
    private readonly Label _total = Ui.Label("");
    private readonly Dictionary<int, (Book Book, int Quantity)> _items = new();

    public CatalogView(AppServices services, User user)
    {
        _services = services;
        _user = user;

        var searchBar = Ui.Bar(DockStyle.Top, Ui.Label("Paieška"), _search, Ui.Button("Ieškoti", Reload));
        var addBar = Ui.Bar(DockStyle.Bottom, Ui.Label("Kiekis"), _quantity, Ui.Button("Į krepšelį", AddToCart));
        var orderBar = Ui.Bar(DockStyle.Bottom,
            Ui.Button("Pašalinti", RemoveFromCart), Ui.Button("Pateikti užsakymą", PlaceOrder), _total);

        var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal };
        split.Panel1.Controls.Add(_books);
        split.Panel1.Controls.Add(addBar);
        split.Panel2.Controls.Add(_cart);
        split.Panel2.Controls.Add(orderBar);

        Controls.Add(split);
        Controls.Add(searchBar);
        ShowCart();
    }

    public override void Reload() =>
        Ui.Fill(_books, _services.Books.Search(_search.Text),
            b => new object[] { b.Title, b.Author, b.Price.ToString("0.00"), b.Stock });

    private void AddToCart()
    {
        Book book = Ui.Selected<Book>(_books);
        int quantity = (int)_quantity.Value + (_items.TryGetValue(book.Id, out var item) ? item.Quantity : 0);
        if (quantity > book.Stock)
            throw new AppException($"Sandėlyje liko tik {book.Stock} vnt.");

        _items[book.Id] = (book, quantity);
        ShowCart();
    }

    private void RemoveFromCart()
    {
        _items.Remove(Ui.Selected<Book>(_cart).Id);
        ShowCart();
    }

    private void PlaceOrder()
    {
        int number = _services.Orders.Place(_user, _items.ToDictionary(p => p.Key, p => p.Value.Quantity));
        _items.Clear();
        ShowCart();
        Reload();
        MessageBox.Show($"Užsakymas Nr. {number} pateiktas.", "Užsakymas");
    }

    private void ShowCart()
    {
        _cart.Rows.Clear();
        foreach (var (book, quantity) in _items.Values)
        {
            int index = _cart.Rows.Add(book.Title, quantity, (book.Price * quantity).ToString("0.00"));
            _cart.Rows[index].Tag = book;
        }

        _total.Text = $"Iš viso: {_items.Values.Sum(i => i.Book.Price * i.Quantity):0.00} €";
    }
}
