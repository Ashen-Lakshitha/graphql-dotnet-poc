using System.ComponentModel.DataAnnotations;

namespace OrdersService.Models;

/// <summary>Body of POST /orders. [ApiController] returns 400 automatically when validation fails.</summary>
public class NewOrderRequest
{
    [Range(1, int.MaxValue, ErrorMessage = "UserId must be a positive number")]
    public int UserId { get; init; }

    [Required, StringLength(100, MinimumLength = 1)]
    public string Item { get; init; } = string.Empty;

    [Range(typeof(decimal), "0.01", "1000000", ErrorMessage = "Total must be between 0.01 and 1,000,000")]
    public decimal Total { get; init; }
}
