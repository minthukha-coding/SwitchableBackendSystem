namespace SwitchableBackend.Application.Interfaces.Common;

public interface IAppMapper
{
    TDestination Map<TDestination>(object source);
}
