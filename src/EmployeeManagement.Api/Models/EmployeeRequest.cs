using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Api.Models;

public sealed class EmployeeRequest
{
    [Required, StringLength(100)]
    public string Name { get; init; } = string.Empty;

    [Required, EmailAddress, StringLength(200)]
    public string Email { get; init; } = string.Empty;

    [Required, StringLength(100)]
    public string Department { get; init; } = string.Empty;
}
