using AutoMapper;
using SwitchableBackend.Application.Interfaces.Common;

namespace SwitchableBackend.Infrastructure.Services.Mapping;

public class AutoMapperAdapter : IAppMapper
{
    private readonly IMapper _mapper;

    public AutoMapperAdapter(IMapper mapper)
    {
        _mapper = mapper;
    }

    public TDestination Map<TDestination>(object source)
    {
        return _mapper.Map<TDestination>(source);
    }
}
