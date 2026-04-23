using SwitchableBackend.Application.DTOs;
using SwitchableBackend.Application.Interfaces.Common;
using SwitchableBackend.Application.Interfaces.Persistence;
using SwitchableBackend.Application.Interfaces.Services;
using SwitchableBackend.Domain.Entities;

namespace SwitchableBackend.Application.Features.Orders;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IValidationService _validationService;
    private readonly IAppMapper _mapper;

    public OrderService(
        IOrderRepository orderRepository,
        IValidationService validationService,
        IAppMapper mapper)
    {
        _orderRepository = orderRepository;
        _validationService = validationService;
        _mapper = mapper;
    }

    public async Task<ResponseModel<OrderDto>> CreateAsync(OrderCreateRequest request, CancellationToken cancellationToken = default)
    {
        var validationDto = _mapper.Map<CustomerValidationDto>(request);
        var validationResult = await _validationService.ValidateCustomerAsync(validationDto, cancellationToken);

        if (!validationResult.IsValid)
        {
            return ResponseModel<OrderDto>.Fail("Validation failed.", validationResult.Errors);
        }

        var order = _mapper.Map<Order>(request);
        order.CreatedAtUtc = DateTime.UtcNow;

        await _orderRepository.AddAsync(order, cancellationToken);
        await _orderRepository.SaveChangesAsync(cancellationToken);

        var dto = _mapper.Map<OrderDto>(order);
        return ResponseModel<OrderDto>.Ok(dto, "Order created successfully.");
    }

    public async Task<ResponseModel<OrderDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default)
    {
        var order = await _orderRepository.GetByIdAsync(id, cancellationToken);
        if (order is null)
        {
            return ResponseModel<OrderDto>.Fail("Order not found.");
        }

        var dto = _mapper.Map<OrderDto>(order);
        return ResponseModel<OrderDto>.Ok(dto);
    }
}
