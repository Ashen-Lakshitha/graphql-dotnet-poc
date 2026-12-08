using OrdersService.Models;

namespace OrdersService.Data;

public interface IOrderStore
{
    IReadOnlyList<Order> GetAll(int? userId = null);
    Order? GetById(int id);
    Order Add(int userId, string item, decimal total);
}
