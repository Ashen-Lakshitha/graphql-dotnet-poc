using GraphQL_POC.Models;

namespace GraphQL_POC.Services;

/// <summary>REST client for OrdersService.</summary>
public interface IOrdersApi
{
    Task<Order?> GetByIdAsync(int id);
    Task<List<Order>> GetAllAsync();
    Task<List<Order>> GetByUserAsync(int userId);

    /// <exception cref="Exceptions.RequestRejectedException">Unknown user or invalid input (HTTP 400).</exception>
    /// <exception cref="Exceptions.DownstreamServiceException">OrdersService or UsersService failed.</exception>
    Task<Order> CreateAsync(NewOrder order);
}
