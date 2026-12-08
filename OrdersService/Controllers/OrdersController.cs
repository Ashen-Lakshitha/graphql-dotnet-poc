using Microsoft.AspNetCore.Mvc;
using OrdersService.Models;
using OrdersService.Services;

namespace OrdersService.Controllers;

/// <summary>
/// No try/catch here: errors are thrown by the service layer and turned into
/// ProblemDetails by GlobalExceptionHandler (404, 400, 502, 500).
/// </summary>
[ApiController]
[Route("orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderService _orders;

    public OrdersController(IOrderService orders) => _orders = orders;

    [HttpGet]
    public ActionResult<IReadOnlyList<Order>> GetAll([FromQuery] int? userId) => Ok(_orders.GetAll(userId));

    [HttpGet("{id:int}")]
    public ActionResult<Order> GetById(int id) => Ok(_orders.GetById(id));

    /// <summary>Creates an order; validates the user over REST (recommended default).</summary>
    [HttpPost]
    public async Task<ActionResult<OrderCreatedResponse>> Create(NewOrderRequest request)
    {
        var created = await _orders.CreateAsync(request, UserLookupMode.Rest);
        return Created($"/orders/{created.Id}", created);
    }

    /// <summary>Demo: same as above, but validates the user over GraphQL.</summary>
    [HttpPost("graphql-demo")]
    public async Task<ActionResult<OrderCreatedResponse>> CreateViaGraphQL(NewOrderRequest request)
    {
        var created = await _orders.CreateAsync(request, UserLookupMode.GraphQL);
        return Created($"/orders/{created.Id}", created);
    }
}
