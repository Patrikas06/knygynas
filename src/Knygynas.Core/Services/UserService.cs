using Knygynas.Core.Data;
using Knygynas.Core.Models;

namespace Knygynas.Core.Services;

/// <summary>Naudotojų valdymas (tik administratoriui).</summary>
public sealed class UserService
{
    private readonly UserRepository _users;
    private readonly AuthService _auth;

    public UserService(UserRepository users, AuthService auth)
    {
        _users = users;
        _auth = auth;
    }

    /// <summary>Grąžina visus naudotojus.</summary>
    public List<User> GetAll(User actor)
    {
        Require(actor);
        return _users.GetAll();
    }

    /// <summary>Sukuria bet kurios rolės paskyrą.</summary>
    public void Add(User actor, string username, string fullName, string password, UserRole role)
    {
        Require(actor);
        _auth.CreateAccount(username, fullName, password, role);
    }

    /// <summary>Keičia rolę arba išjungia paskyrą. Savo paskyros keisti negalima.</summary>
    public void Update(User actor, int userId, UserRole role, bool isActive)
    {
        Require(actor);
        if (actor.Id == userId)
            throw new AppException("Negalite keisti savo paskyros rolės ar jos išjungti.");
        _users.Update(userId, role, isActive);
    }

    private static void Require(User actor)
    {
        if (actor.Role != UserRole.Administrator)
            throw new AccessDeniedException();
    }
}
