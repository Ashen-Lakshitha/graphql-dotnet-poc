using OrdersService.Data;
using OrdersService.Exceptions;
using OrdersService.Models;

namespace OrdersService.Services;

public class OrderService : IOrderService
{
    private readonly IOrderStore _store;
    private readonly IUsersClient _usersClient;

    public OrderService(IOrderStore store, IUsersClient usersClient)
    {
        _store = store;
        _usersClient = usersClient;
    }

    public IReadOnlyList<Order> GetAll(int? userId = null) => _store.GetAll(userId);

    public Order GetById(int id) => _store.GetById(id) ?? throw new NotFoundException("Order", id);

    public async Task<OrderCreatedResponse> CreateAsync(NewOrderRequest request, UserLookupMode mode)
    {
        // service-to-service call: does the user exist?
        var user = mode == UserLookupMode.GraphQL
            ? await _usersClient.GetUserViaGraphQLAsync(request.UserId)
            : await _usersClient.GetUserViaRestAsync(request.UserId);

        if (user is null) throw new UserNotFoundException(request.UserId);

        var order = _store.Add(request.UserId, request.Item, request.Total);

        return new OrderCreatedResponse(order.Id, order.UserId, order.Item, order.Total,
            user.Name, mode == UserLookupMode.GraphQL ? "graphql" : "rest");
    }
}
