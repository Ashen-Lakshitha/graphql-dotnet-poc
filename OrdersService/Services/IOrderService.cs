using OrdersService.Models;

namespace OrdersService.Services;

public interface IOrderService
{
    IReadOnlyList<Order> GetAll(int? userId = null);

    /// <exception cref="Exceptions.NotFoundException">The order does not exist.</exception>
    Order GetById(int id);

    /// <summary>Validates the user via UsersService, then creates the order.</summary>
    /// <exception cref="Exceptions.UserNotFoundException">The user does not exist.</exception>
    /// <exception cref="Exceptions.DownstreamServiceException">UsersService failed.</exception>
    Task<OrderCreatedResponse> CreateAsync(NewOrderRequest request, UserLookupMode mode);
}
