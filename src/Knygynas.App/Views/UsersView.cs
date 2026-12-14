using Knygynas.Core;
using Knygynas.Core.Models;

namespace Knygynas.App.Views;

/// <summary>Administratoriaus naudotojų valdymas.</summary>
internal sealed class UsersView : TabView
{
    private static readonly string[] RoleNames = ["Administratorius", "Vadybininkas", "Vartotojas"];

    private readonly AppServices _services;
    private readonly User _user;
    private readonly DataGridView _users = Ui.Grid(
        ("Prisijungimo vardas", 25), ("Vardas ir pavardė", 35), ("Rolė", 20), ("Aktyvus", 10));

    public UsersView(AppServices services, User user)
    {
        _services = services;
        _user = user;

        var actions = Ui.Bar(DockStyle.Bottom,
            Ui.Button("Naujas naudotojas", Add),
            Ui.Button("Keisti rolę", ChangeRole),
            Ui.Button("Įjungti / išjungti", ToggleActive));

        Controls.Add(_users);
        Controls.Add(actions);
    }

    public override void Reload() =>
        Ui.Fill(_users, _services.Users.GetAll(_user),
            u => new object[] { u.Username, u.FullName, u.RoleName, u.IsActive ? "Taip" : "Ne" });

    // Sąrašo eilės tvarka sutampa su UserRole reikšmėmis.
    private static ComboBox RoleBox(UserRole selected)
    {
        var box = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        box.Items.AddRange(RoleNames);
        box.SelectedIndex = (int)selected;
        return box;
    }

    private void Add()
    {
        var username = new TextBox();
        var fullName = new TextBox();
        var password = new TextBox { UseSystemPasswordChar = true };
        var role = RoleBox(UserRole.Customer);

        using var dialog = new InputDialog(
            "Naujas naudotojas",
            () => Ui.Run(() => _services.Users.Add(
                _user, username.Text, fullName.Text, password.Text, (UserRole)role.SelectedIndex)),
            ("Prisijungimo vardas", username),
            ("Vardas ir pavardė", fullName),
            ("Slaptažodis", password),
            ("Rolė", role));

        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
            Reload();
    }

    private void ChangeRole()
    {
        User target = Ui.Selected<User>(_users);
        var role = RoleBox(target.Role);

        using var dialog = new InputDialog(
            $"Rolė: {target.Username}",
            () => Ui.Run(() => _services.Users.Update(_user, target.Id, (UserRole)role.SelectedIndex, target.IsActive)),
            ("Rolė", role));

        if (dialog.ShowDialog(FindForm()) == DialogResult.OK)
            Reload();
    }

    private void ToggleActive()
    {
        User target = Ui.Selected<User>(_users);
        _services.Users.Update(_user, target.Id, target.Role, !target.IsActive);
        Reload();
    }
}
