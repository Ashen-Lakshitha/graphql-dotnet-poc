using GraphQL_POC.Models;
using GraphQL_POC.Services;
using HotChocolate;
using HotChocolate.Types;

namespace GraphQL_POC.GraphQL;

/// <summary>Adds Order.user: resolved from UsersService.</summary>
[ExtendObjectType(typeof(Order))]
public class OrderExtensions
{
    public Task<User?> GetUser([Parent] Order order, [Service] IUsersApi users) =>
        users.GetByIdAsync(order.UserId);
}
