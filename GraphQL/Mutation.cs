using GraphQL_POC.Models;
using GraphQL_POC.Services;
using HotChocolate;

namespace GraphQL_POC.GraphQL;

public class Mutation
{
    /// <summary>
    /// OrdersService validates the user by calling UsersService (service-to-service).
    /// Failures are thrown as exceptions and shaped by GraphQLErrorFilter
    /// (USER_NOT_FOUND, BAD_REQUEST, DOWNSTREAM_UNAVAILABLE).
    /// </summary>
    public Task<Order> CreateOrder(int userId, string item, decimal total, [Service] IOrdersApi orders) =>
        orders.CreateAsync(new NewOrder(userId, item, total));
}
