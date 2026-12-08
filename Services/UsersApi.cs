using GraphQL_POC.Models;

namespace GraphQL_POC.Services;

public class UsersApi : IUsersApi
{
    private const string Service = "UsersService";
    private readonly HttpClient _http;

    public UsersApi(HttpClient http) => _http = http;

    public Task<User?> GetByIdAsync(int id) => _http.GetOrNullAsync<User>($"/users/{id}", Service);

    public async Task<List<User>> GetAllAsync() =>
        await _http.GetOrNullAsync<List<User>>("/users", Service) ?? [];
}
