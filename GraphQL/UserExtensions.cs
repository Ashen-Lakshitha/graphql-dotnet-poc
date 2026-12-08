using GraphQL_POC.Models;
using GraphQL_POC.Services;
using HotChocolate;
using HotChocolate.Types;

namespace GraphQL_POC.GraphQL;

/// <summary>Adds User.orders: resolved from OrdersService.</summary>
[ExtendObjectType(typeof(User))]
public class UserExtensions
{
    public Task<List<Order>> GetOrders([Parent] User user, [Service] IOrdersApi orders) =>
        orders.GetByUserAsync(user.Id);
}
