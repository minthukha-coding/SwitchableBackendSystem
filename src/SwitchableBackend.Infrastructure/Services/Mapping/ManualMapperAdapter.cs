using SwitchableBackend.Application.DTOs;
using SwitchableBackend.Application.Interfaces.Common;
using SwitchableBackend.Domain.Entities;

namespace SwitchableBackend.Infrastructure.Services.Mapping;

public class ManualMapperAdapter : IAppMapper
{
    public TDestination Map<TDestination>(object source)
    {
        object result = source switch
        {
            OrderCreateRequest request when typeof(TDestination) == typeof(Order) => new Order
            {
                CustomerName = request.CustomerName,
                CustomerEmail = request.CustomerEmail,
                Amount = request.Amount
            },
            OrderCreateRequest request when typeof(TDestination) == typeof(CustomerValidationDto) => new CustomerValidationDto
            {
                CustomerName = request.CustomerName,
                CustomerEmail = request.CustomerEmail
            },
            Order order when typeof(TDestination) == typeof(OrderDto) => new OrderDto
            {
                Id = order.Id,
                CustomerName = order.CustomerName,
                CustomerEmail = order.CustomerEmail,
                Amount = order.Amount,
                CreatedAtUtc = order.CreatedAtUtc
            },
            _ => throw new NotSupportedException($"Mapping from {source.GetType().Name} to {typeof(TDestination).Name} is not configured.")
        };

        return (TDestination)result;
    }
}
