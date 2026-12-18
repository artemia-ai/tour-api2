using System.ComponentModel.DataAnnotations;

namespace TourApi.Api.Contracts;

public record TourResponse(int TourId, string TourCode, string Destination, string Description,
    decimal Price, DateOnly StartDate, DateOnly EndDate);

public class TourRequest
{
    [Required, StringLength(20)]
    public string TourCode { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Destination { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 10000000)]
    public decimal Price { get; set; }

    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
}