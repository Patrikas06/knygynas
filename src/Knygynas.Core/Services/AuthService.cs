using Knygynas.Core.Data;
using Knygynas.Core.Models;
using Knygynas.Core.Security;

namespace Knygynas.Core.Services;

/// <summary>Prisijungimas ir registracija.</summary>
public sealed class AuthService
{
    private readonly UserRepository _users;

    public AuthService(UserRepository users) => _users = users;

    /// <summary>Grąžina prisijungusį naudotoją arba meta klaidą.</summary>
    public User Login(string username, string password)
    {
        var found = _users.FindByUsername(username.Trim());
        if (found is null || !PasswordHasher.Verify(password, found.Value.PasswordHash))
            throw new AppException("Neteisingas prisijungimo vardas arba slaptažodis.");
        if (!found.Value.User.IsActive)
            throw new AppException("Paskyra išjungta. Kreipkitės į administratorių.");
        return found.Value.User;
    }

    /// <summary>Naujo vartotojo savarankiška registracija.</summary>
    public void Register(string username, string fullName, string password) =>
        CreateAccount(username, fullName, password, UserRole.Customer);

    internal void CreateAccount(string username, string fullName, string password, UserRole role)
    {
        username = username.Trim();
        fullName = fullName.Trim();

        if (username.Length < 3)
            throw new AppException("Prisijungimo vardas turi būti bent 3 simbolių.");
        if (fullName.Length == 0)
            throw new AppException("Įveskite vardą ir pavardę.");
        if (password.Length < 6)
            throw new AppException("Slaptažodis turi būti bent 6 simbolių.");

        _users.Add(username, fullName, PasswordHasher.Hash(password), role);
    }
}
