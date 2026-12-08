using GraphQL_POC.Exceptions;
using GraphQL_POC.Models;
using GraphQL_POC.Services;
using Microsoft.AspNetCore.Mvc;

namespace GraphQL_POC.Controllers;

/// <summary>REST endpoints for orders on the gateway; OrdersService still validates the user.</summary>
[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrdersApi _orders;

    public OrdersController(IOrdersApi orders) => _orders = orders;

    /// <summary>GET /api/orders → OrdersService GET /orders</summary>
    [HttpGet]
    public async Task<ActionResult<List<Order>>> GetAll() => Ok(await _orders.GetAllAsync());

    /// <summary>GET /api/orders/{id} → OrdersService GET /orders/{id}</summary>
    [HttpGet("{id:int}")]
    public async Task<ActionResult<Order>> GetById(int id) =>
        Ok(await _orders.GetByIdAsync(id) ?? throw new NotFoundException("Order", id));

    /// <summary>
    /// POST /api/orders → OrdersService POST /orders (which checks the user with UsersService).
    /// An unknown user comes back as 400 USER_NOT_FOUND; a service outage as 502.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Order>> Create(NewOrder order)
    {
        var created = await _orders.CreateAsync(order);
        return Created($"/api/orders/{created.Id}", created);
    }
}
