using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SwitchableBackend.Application.Features.Orders;
using SwitchableBackend.Application.Interfaces.Common;
using SwitchableBackend.Application.Interfaces.Persistence;
using SwitchableBackend.Application.Interfaces.Services;
using SwitchableBackend.Infrastructure.Options;
using SwitchableBackend.Infrastructure.Persistence;
using SwitchableBackend.Infrastructure.Persistence.Repositories;
using SwitchableBackend.Infrastructure.Services.Mapping;
using SwitchableBackend.Infrastructure.Services.Validation;

namespace SwitchableBackend.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<DatabaseSettings>(configuration.GetSection("DatabaseSettings"));
        services.Configure<ValidationSettings>(configuration.GetSection("ValidationSettings"));
        services.Configure<MappingSettings>(configuration.GetSection("MappingSettings"));

        var dbSettings = configuration.GetSection("DatabaseSettings").Get<DatabaseSettings>()
            ?? throw new InvalidOperationException("DatabaseSettings section is missing.");

        services.AddDbContext<AppDbContext>(options =>
        {
            if (dbSettings.Provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
            {
                options.UseSqlServer(dbSettings.ConnectionString);
            }
            else if (dbSettings.Provider.Equals("MySql", StringComparison.OrdinalIgnoreCase))
            {
                options.UseMySql(dbSettings.ConnectionString, ServerVersion.AutoDetect(dbSettings.ConnectionString));
            }
            else
            {
                throw new InvalidOperationException($"Unsupported database provider: {dbSettings.Provider}");
            }
        });

        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderService, OrderService>();

        RegisterValidation(services, configuration);
        RegisterMapper(services, configuration);

        return services;
    }

    private static void RegisterValidation(IServiceCollection services, IConfiguration configuration)
    {
        var validationSettings = configuration.GetSection("ValidationSettings").Get<ValidationSettings>() ?? new ValidationSettings();

        if (validationSettings.Mode.Equals("Local", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IValidationService, LocalValidationService>();
        }
        else if (validationSettings.Mode.Equals("External", StringComparison.OrdinalIgnoreCase))
        {
            if (string.IsNullOrWhiteSpace(validationSettings.BaseUrl))
                throw new InvalidOperationException("ValidationSettings:BaseUrl is required when using External validation mode.");

            services.AddHttpClient<IValidationService, ExternalValidationService>(client =>
            {
                client.BaseAddress = new Uri(validationSettings.BaseUrl);
            });
        }
        else
        {
            throw new InvalidOperationException($"Unsupported validation mode: {validationSettings.Mode}");
        }
    }

    private static void RegisterMapper(IServiceCollection services, IConfiguration configuration)
    {
        var mappingSettings = configuration.GetSection("MappingSettings").Get<MappingSettings>() ?? new MappingSettings();

        if (mappingSettings.Mode.Equals("AutoMapper", StringComparison.OrdinalIgnoreCase))
        {
            services.AddAutoMapper(typeof(MappingProfile).Assembly);
            services.AddScoped<IAppMapper, AutoMapperAdapter>();
        }
        else if (mappingSettings.Mode.Equals("Manual", StringComparison.OrdinalIgnoreCase))
        {
            services.AddScoped<IAppMapper, ManualMapperAdapter>();
        }
        else
        {
            throw new InvalidOperationException($"Unsupported mapping mode: {mappingSettings.Mode}");
        }
    }
}
