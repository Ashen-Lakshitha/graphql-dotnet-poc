using Microsoft.AspNetCore.Mvc;
using UsersService.Exceptions;
using UsersService.Models;
using UsersService.Services;

namespace UsersService.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _users;

    public UsersController(IUserService users) => _users = users;

    [HttpGet]
    public ActionResult<IReadOnlyList<User>> GetAll() => Ok(_users.GetAll());

    /// <summary>Returns 404 ProblemDetails (via GlobalExceptionHandler) when the user does not exist.</summary>
    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id) =>
        Ok(_users.GetById(id) ?? throw new NotFoundException("User", id));
}
