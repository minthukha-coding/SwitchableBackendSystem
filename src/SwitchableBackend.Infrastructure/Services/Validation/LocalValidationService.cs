using SwitchableBackend.Application.DTOs;
using SwitchableBackend.Application.Interfaces.Services;

namespace SwitchableBackend.Infrastructure.Services.Validation;

public class LocalValidationService : IValidationService
{
    public Task<ValidationResult> ValidateCustomerAsync(CustomerValidationDto dto, CancellationToken cancellationToken = default)
    {
        var result = new ValidationResult();

        if (string.IsNullOrWhiteSpace(dto.CustomerName))
            result.Errors.Add("Customer name is required.");

        if (string.IsNullOrWhiteSpace(dto.CustomerEmail))
            result.Errors.Add("Customer email is required.");
        else if (!dto.CustomerEmail.Contains('@'))
            result.Errors.Add("Customer email is invalid.");

        return Task.FromResult(result);
    }
}
