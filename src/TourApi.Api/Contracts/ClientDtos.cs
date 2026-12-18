using System.ComponentModel.DataAnnotations;

namespace TourApi.Api.Contracts;

public record ClientResponse(int ClientId, string Phone, string FullName, string? Email, DateTime? CreatedAt);

public class ClientRequest
{
    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress, StringLength(100)]
    public string? Email { get; set; }
}