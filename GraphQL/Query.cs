using GraphQL_POC.Models;
using GraphQL_POC.Services;
using HotChocolate;

namespace GraphQL_POC.GraphQL;

public class Query
{
    public Task<User?> GetUser(int id, [Service] IUsersApi users) => users.GetByIdAsync(id);

    public Task<List<User>> GetUsers([Service] IUsersApi users) => users.GetAllAsync();

    public Task<Order?> GetOrder(int id, [Service] IOrdersApi orders) => orders.GetByIdAsync(id);

    public Task<List<Order>> GetOrders([Service] IOrdersApi orders) => orders.GetAllAsync();
}
