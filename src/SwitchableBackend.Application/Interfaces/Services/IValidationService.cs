using SwitchableBackend.Application.DTOs;

namespace SwitchableBackend.Application.Interfaces.Services;

public interface IValidationService
{
    Task<ValidationResult> ValidateCustomerAsync(CustomerValidationDto dto, CancellationToken cancellationToken = default);
}
