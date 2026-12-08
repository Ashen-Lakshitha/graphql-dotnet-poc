using HotChocolate;
using UsersService.Models;
using UsersService.Services;

namespace UsersService.GraphQL;

/// <summary>GraphQL API over the same IUserService the REST controller uses.</summary>
public class Query
{
    public User? GetUser(int id, [Service] IUserService users) => users.GetById(id);

    public IReadOnlyList<User> GetUsers([Service] IUserService users) => users.GetAll();
}
