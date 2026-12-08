using GraphQL_POC.Models;

namespace GraphQL_POC.Services;

public class OrdersApi : IOrdersApi
{
    private const string Service = "OrdersService";
    private readonly HttpClient _http;

    public OrdersApi(HttpClient http) => _http = http;

    public Task<Order?> GetByIdAsync(int id) => _http.GetOrNullAsync<Order>($"/orders/{id}", Service);

    public async Task<List<Order>> GetAllAsync() =>
        await _http.GetOrNullAsync<List<Order>>("/orders", Service) ?? [];

    public async Task<List<Order>> GetByUserAsync(int userId) =>
        await _http.GetOrNullAsync<List<Order>>($"/orders?userId={userId}", Service) ?? [];

    public Task<Order> CreateAsync(NewOrder order) =>
        HttpClientExtensions.RunAsync(Service, async () =>
        {
            using var response = await _http.PostAsJsonAsync("/orders", order);
            await response.ThrowIfFailedAsync(Service); // 400 → RequestRejectedException (e.g. USER_NOT_FOUND)
            return (await response.Content.ReadFromJsonAsync<Order>())!;
        });
}
