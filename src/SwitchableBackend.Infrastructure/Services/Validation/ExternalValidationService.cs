using System.Net.Http.Json;
using SwitchableBackend.Application.DTOs;
using SwitchableBackend.Application.Interfaces.Services;

namespace SwitchableBackend.Infrastructure.Services.Validation;

public class ExternalValidationService : IValidationService
{
    private readonly HttpClient _httpClient;

    public ExternalValidationService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ValidationResult> ValidateCustomerAsync(CustomerValidationDto dto, CancellationToken cancellationToken = default)
    {
        var response = await _httpClient.PostAsJsonAsync("api/validate/customer", dto, cancellationToken);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<ValidationResult>(cancellationToken: cancellationToken)
               ?? new ValidationResult();
    }
}
