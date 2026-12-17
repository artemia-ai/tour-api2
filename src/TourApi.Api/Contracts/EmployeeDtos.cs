using System.ComponentModel.DataAnnotations;

namespace TourApi.Api.Contracts;

public record EmployeeResponse(int EmployeeId, string Login, string FullName, string Role);

public class EmployeeRequest
{
    [Required, StringLength(50)]
    public string Login { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Role { get; set; } = "менеджер";
}