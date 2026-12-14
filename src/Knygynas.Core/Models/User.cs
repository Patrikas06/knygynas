namespace Knygynas.Core.Models;

/// <summary>Naudotojo rolė sistemoje.</summary>
public enum UserRole
{
    Administrator,
    Manager,
    Customer
}

/// <summary>Bendra visų naudotojų klasė. Konkrečią rolę nusako paveldėjusi klasė.</summary>
public abstract class User
{
    public int Id { get; init; }
    public required string Username { get; init; }
    public required string FullName { get; init; }
    public bool IsActive { get; init; } = true;

    public abstract UserRole Role { get; }

    /// <summary>Rolės pavadinimas, rodomas sąsajoje.</summary>
    public abstract string RoleName { get; }

    /// <summary>Sukuria rolę atitinkantį naudotojo objektą.</summary>
    public static User Create(UserRole role, int id, string username, string fullName, bool isActive) => role switch
    {
        UserRole.Administrator => new Administrator { Id = id, Username = username, FullName = fullName, IsActive = isActive },
        UserRole.Manager => new Manager { Id = id, Username = username, FullName = fullName, IsActive = isActive },
        UserRole.Customer => new Customer { Id = id, Username = username, FullName = fullName, IsActive = isActive },
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };
}

public sealed class Administrator : User
{
    public override UserRole Role => UserRole.Administrator;
    public override string RoleName => "Administratorius";
}

public sealed class Manager : User
{
    public override UserRole Role => UserRole.Manager;
    public override string RoleName => "Vadybininkas";
}

public sealed class Customer : User
{
    public override UserRole Role => UserRole.Customer;
    public override string RoleName => "Vartotojas";
}
