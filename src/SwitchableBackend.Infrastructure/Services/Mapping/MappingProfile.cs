using AutoMapper;
using SwitchableBackend.Application.DTOs;
using SwitchableBackend.Domain.Entities;

namespace SwitchableBackend.Infrastructure.Services.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<OrderCreateRequest, Order>();
        CreateMap<OrderCreateRequest, CustomerValidationDto>();
        CreateMap<Order, OrderDto>();
    }
}
