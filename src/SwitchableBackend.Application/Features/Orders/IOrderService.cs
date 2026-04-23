using SwitchableBackend.Application.DTOs;

namespace SwitchableBackend.Application.Features.Orders;

public interface IOrderService
{
    Task<ResponseModel<OrderDto>> CreateAsync(OrderCreateRequest request, CancellationToken cancellationToken = default);
    Task<ResponseModel<OrderDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
}
