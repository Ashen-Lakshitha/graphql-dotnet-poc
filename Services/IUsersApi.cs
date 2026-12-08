using GraphQL_POC.Models;

namespace GraphQL_POC.Services;

/// <summary>REST client for UsersService.</summary>
public interface IUsersApi
{
    Task<User?> GetByIdAsync(int id);
    Task<List<User>> GetAllAsync();
}
