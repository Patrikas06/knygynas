using Knygynas.Core;
using Knygynas.Core.Models;

namespace Knygynas.App.Views;

/// <summary>Vadybininko knygų valdymas.</summary>
internal sealed class ManageBooksView : TabView
{
    private readonly AppServices _services;
    private readonly User _user;
    private readonly TextBox _search = new() { Width = 250 };
    private readonly DataGridView _books = Ui.Grid(
        ("Pavadinimas", 30), ("Autorius", 30), ("ISBN", 18), ("Kaina, €", 10), ("Likutis", 10));

    public ManageBooksView(AppServices services, User user)
    {
        _services = services;
        _user = user;

        var searchBar = Ui.Bar(DockStyle.Top, Ui.Label("Paieška"), _search, Ui.Button("Ieškoti", Reload));
        var actions = Ui.Bar(DockStyle.Bottom,
            Ui.Button("Nauja knyga", () => Edit(null)),
            Ui.Button("Redaguoti", () => Edit(Ui.Selected<Book>(_books))),
            Ui.Button("Pašalinti", Remove));

        Controls.Add(_books);
        Controls.Add(searchBar);
        Controls.Add(actions);
    }

    public override void Reload() =>
        Ui.Fill(_books, _services.Books.Search(_search.Text),
            b => new object[] { b.Title, b.Author, b.Isbn, b.Price.ToString("0.00"), b.Stock });

    private void Edit(Book? book)
    {
        var title = new TextBox { Text = book?.Title ?? "" };
        var author = new TextBox { Text = book?.Author ?? "" };
        var isbn = new TextBox { Text = book?.Isbn ?? "" };
        var price = new NumericUpDown { DecimalPlaces = 2, Maximum = 10_000, Value = book?.Price ?? 0 };
        var stock = new NumericUpDown { Maximum = 100_000, Value = book?.Stock ?? 0 };

        using var dialog = new InputDialog(
            book is null ? "Nauja knyga" : "Knygos redagavimas",
            () => Ui.Run(() => _services.Books.Save(_user, new Book
            {
                Id = book?.Id ?? 0,
                Title = title.Text.Trim(),
                Author = author.Text.Trim(),
                Isbn = isbn.Text.Trim(),
                Price = price.Value,
                Stock = (int)stock.Value
            })),
            ("Pavadinimas", title),
            ("Autorius", author),
            ("ISBN", isbn),
            ("Kaina, €", price),
            ("Likutis", stock));

        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
            Reload();
    }

    private void Remove()
    {
        Book book = Ui.Selected<Book>(_books);
        if (!Ui.Confirm($"Pašalinti knygą „{book.Title}“ iš katalogo?")) return;

        _services.Books.Remove(_user, book.Id);
        Reload();
    }
}
