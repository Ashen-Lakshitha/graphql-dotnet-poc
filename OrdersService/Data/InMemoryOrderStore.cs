using OrdersService.Models;

namespace OrdersService.Data;

/// <summary>In-memory order data (no database for the POC). Registered as a singleton.</summary>
public class InMemoryOrderStore : IOrderStore
{
    private readonly object _lock = new();
    private readonly List<Order> _orders =
    [
        new(101, 1, "Laptop", 1200),
        new(102, 1, "Mouse", 25),
        new(103, 2, "Keyboard", 80),
    ];

    public IReadOnlyList<Order> GetAll(int? userId = null)
    {
        lock (_lock)
            return _orders.Where(o => userId is null || o.UserId == userId).ToList();
    }

    public Order? GetById(int id)
    {
        lock (_lock)
            return _orders.FirstOrDefault(o => o.Id == id);
    }

    public Order Add(int userId, string item, decimal total)
    {
        lock (_lock)
        {
            var order = new Order(_orders.Max(o => o.Id) + 1, userId, item, total);
            _orders.Add(order);
            return order;
        }
    }
}
