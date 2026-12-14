using Knygynas.App.Views;
using Knygynas.Core;
using Knygynas.Core.Models;

namespace Knygynas.App;

/// <summary>Pagrindinis langas; skirtukai priklauso nuo naudotojo rolės.</summary>
internal sealed class MainForm : Form
{
    private readonly TabControl _tabs = new() { Dock = DockStyle.Fill };

    public bool LoggedOut { get; private set; }

    public MainForm(AppServices services, User user)
    {
        Text = $"Knygynas – {user.FullName} ({user.RoleName})";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(900, 600);
        MinimumSize = new Size(700, 450);

        switch (user.Role)
        {
            case UserRole.Administrator:
                AddTab("Naudotojai", new UsersView(services, user));
                break;
            case UserRole.Manager:
                AddTab("Knygos", new ManageBooksView(services, user));
                AddTab("Užsakymai", new OrdersView(services, user));
                break;
            case UserRole.Customer:
                AddTab("Katalogas", new CatalogView(services, user));
                AddTab("Mano užsakymai", new OrdersView(services, user));
                break;
        }

        var logout = Ui.Button("Atsijungti", () =>
        {
            LoggedOut = true;
            Close();
        });
        var top = Ui.Bar(DockStyle.Top, logout);
        top.FlowDirection = FlowDirection.RightToLeft;

        Controls.Add(_tabs);
        Controls.Add(top);

        _tabs.SelectedIndexChanged += (_, _) => ReloadCurrent();
        Load += (_, _) => ReloadCurrent();
    }

    private void AddTab(string title, TabView view)
    {
        var page = new TabPage(title);
        view.Dock = DockStyle.Fill;
        page.Controls.Add(view);
        _tabs.TabPages.Add(page);
    }

    private void ReloadCurrent()
    {
        if (_tabs.SelectedTab?.Controls[0] is TabView view)
            Ui.Run(view.Reload);
    }
}
