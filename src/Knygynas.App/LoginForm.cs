using Knygynas.Core;
using Knygynas.Core.Models;

namespace Knygynas.App;

/// <summary>Prisijungimo langas su registracija.</summary>
internal sealed class LoginForm : Form
{
    private readonly TextBox _username = new() { Width = 220 };
    private readonly TextBox _password = new() { Width = 220, UseSystemPasswordChar = true };

    public User? User { get; private set; }

    public LoginForm(AppServices services)
    {
        Text = "Knygynas – prisijungimas";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        StartPosition = FormStartPosition.CenterScreen;
        MaximizeBox = false;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;

        var login = Ui.Button("Prisijungti", () =>
        {
            User = services.Auth.Login(_username.Text, _password.Text);
            DialogResult = DialogResult.OK;
        });
        var register = Ui.Button("Registruotis", () => Register(services));

        var table = new TableLayoutPanel { ColumnCount = 2, AutoSize = true, Padding = new Padding(20) };
        table.Controls.Add(Ui.Label("Prisijungimo vardas"));
        table.Controls.Add(_username);
        table.Controls.Add(Ui.Label("Slaptažodis"));
        table.Controls.Add(_password);
        var buttons = Ui.Bar(DockStyle.None, login, register);
        table.Controls.Add(buttons);
        table.SetColumnSpan(buttons, 2);

        Controls.Add(table);
        AcceptButton = login;
    }

    private void Register(AppServices services)
    {
        var username = new TextBox();
        var fullName = new TextBox();
        var password = new TextBox { UseSystemPasswordChar = true };

        using var dialog = new InputDialog(
            "Registracija",
            () => Ui.Run(() => services.Auth.Register(username.Text, fullName.Text, password.Text)),
            ("Prisijungimo vardas", username),
            ("Vardas ir pavardė", fullName),
            ("Slaptažodis", password));

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _username.Text = username.Text.Trim();
            _password.Clear();
            MessageBox.Show("Paskyra sukurta. Dabar galite prisijungti.", "Registracija");
        }
    }
}
