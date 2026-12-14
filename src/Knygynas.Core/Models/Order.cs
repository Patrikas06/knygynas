namespace Knygynas.Core.Models;

/// <summary>Užsakymo būsena.</summary>
public enum OrderStatus
{
    New,
    Confirmed,
    Completed,
    Cancelled
}

/// <summary>Viena užsakymo eilutė. Kaina užfiksuojama užsakymo metu.</summary>
public sealed record OrderItem(int BookId, string Title, int Quantity, decimal UnitPrice)
{
    public decimal LineTotal => Quantity * UnitPrice;
}

/// <summary>Užsakymas su jo eilutėmis.</summary>
public sealed class Order
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public required string CustomerName { get; init; }
    public DateTime CreatedAt { get; init; }
    public OrderStatus Status { get; init; }
    public required IReadOnlyList<OrderItem> Items { get; init; }

    public decimal Total => Items.Sum(item => item.LineTotal);

    public string StatusName => Status switch
    {
        OrderStatus.New => "Naujas",
        OrderStatus.Confirmed => "Patvirtintas",
        OrderStatus.Completed => "Įvykdytas",
        OrderStatus.Cancelled => "Atšauktas",
        _ => Status.ToString()
    };

    /// <summary>Ar iš dabartinės būsenos leidžiama pereiti į nurodytą.</summary>
    public static bool CanChange(OrderStatus from, OrderStatus to) => (from, to) switch
    {
        (OrderStatus.New, OrderStatus.Confirmed) => true,
        (OrderStatus.New, OrderStatus.Cancelled) => true,
        (OrderStatus.Confirmed, OrderStatus.Completed) => true,
        (OrderStatus.Confirmed, OrderStatus.Cancelled) => true,
        _ => false
    };
}
