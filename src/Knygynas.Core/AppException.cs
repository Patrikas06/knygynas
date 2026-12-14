namespace Knygynas.Core;

/// <summary>Klaida, kurios tekstą galima parodyti naudotojui.</summary>
public class AppException : Exception
{
    public AppException(string message) : base(message) { }
}

/// <summary>Naudotojo rolė neleidžia atlikti veiksmo.</summary>
public sealed class AccessDeniedException : AppException
{
    public AccessDeniedException() : base("Neturite teisės atlikti šio veiksmo.") { }
}
