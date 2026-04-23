namespace SwitchableBackend.Application.DTOs;

public class OrderCreateRequest
{
    public string CustomerName { get; set; } = string.Empty;
    public string CustomerEmail { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}
