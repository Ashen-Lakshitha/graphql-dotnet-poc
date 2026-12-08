using GraphQL_POC.Exceptions;
using GraphQL_POC.Models;
using GraphQL_POC.Services;
using Microsoft.AspNetCore.Mvc;

namespace GraphQL_POC.Controllers;

/// <summary>
/// REST endpoints on the gateway, next to /graphql. They use the same REST clients
/// (UsersApi, OrdersApi) as the GraphQL resolvers, so both styles return the same data.
/// </summary>
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUsersApi _users;
    private readonly IOrdersApi _orders;

    public UsersController(IUsersApi users, IOrdersApi orders)
    {
        _users = users;
        _orders = orders;
    }

    /// <summary>GET /api/users → UsersService GET /users</summary>
    [HttpGet]
    public async Task<ActionResult<List<User>>> GetAll() => Ok(await _users.GetAllAsync());

    /// <summary>GET /api/users/{id} → UsersService GET /users/{id}</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<User>> GetById(int id) =>
        Ok(await _users.GetByIdAsync(id) ?? throw new NotFoundException("User", id));

    /// <summary>
    /// GET /api/users/{id}/with-orders → the REST equivalent of the GraphQL query
    /// { user(id) { ... orders { ... } } }: the gateway calls both services and combines the results.
    /// The response shape is fixed by this endpoint.
    /// </summary>
    [HttpGet("{id:int}/with-orders")]
    public async Task<ActionResult<UserWithOrders>> GetWithOrders(int id)
    {
        var userTask = _users.GetByIdAsync(id);
        var ordersTask = _orders.GetByUserAsync(id);
        await Task.WhenAll(userTask, ordersTask);   // both services are called in parallel

        var user = userTask.Result ?? throw new NotFoundException("User", id);
        return Ok(new UserWithOrders(user.Id, user.Name, user.Email, ordersTask.Result));
    }
}
