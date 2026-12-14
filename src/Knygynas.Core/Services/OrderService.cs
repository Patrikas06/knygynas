using Knygynas.Core.Data;
using Knygynas.Core.Models;

namespace Knygynas.Core.Services;

/// <summary>Užsakymų taisyklės pagal rolę.</summary>
public sealed class OrderService
{
    private readonly OrderRepository _orders;

    public OrderService(OrderRepository orders) => _orders = orders;

    /// <summary>Vartotojas pateikia krepšelį (knygos numeris → kiekis).</summary>
    public int Place(User actor, IReadOnlyDictionary<int, int> quantities)
    {
        if (actor.Role != UserRole.Customer)
            throw new AccessDeniedException();
        if (quantities.Count == 0)
            throw new AppException("Krepšelis tuščias.");
        if (quantities.Values.Any(q => q <= 0))
            throw new AppException("Kiekis turi būti didesnis už nulį.");

        return _orders.Create(actor.Id, quantities);
    }

    /// <summary>Vartotojas mato savo, vadybininkas – visus užsakymus.</summary>
    public List<Order> GetVisible(User actor) => actor.Role switch
    {
        UserRole.Customer => _orders.GetAll(actor.Id),
        UserRole.Manager => _orders.GetAll(),
        _ => throw new AccessDeniedException()
    };

    /// <summary>Keičia būseną. Vartotojas gali tik atšaukti savo naują užsakymą.</summary>
    public void ChangeStatus(User actor, int orderId, OrderStatus status)
    {
        Order order = GetVisible(actor).FirstOrDefault(o => o.Id == orderId)
            ?? throw new AppException("Užsakymas nerastas.");

        if (actor.Role == UserRole.Customer &&
            (status != OrderStatus.Cancelled || order.Status != OrderStatus.New))
            throw new AppException("Galite atšaukti tik naują, dar nepatvirtintą užsakymą.");
        if (!Order.CanChange(order.Status, status))
            throw new AppException("Toks būsenos keitimas negalimas.");

        _orders.ChangeStatus(orderId, order.Status, status);
    }
}
