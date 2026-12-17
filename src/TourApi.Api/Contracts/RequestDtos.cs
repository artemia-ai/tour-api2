using System.ComponentModel.DataAnnotations;

namespace TourApi.Api.Contracts;

public record RequestResponse(int RequestId, string RequestNumber, int ClientId, int TourId,
    int EmployeeId, string Status, decimal TotalPrice, DateTime? CreatedAt);

public class RequestCreate
{
    [Range(1, int.MaxValue)] public int ClientId { get; set; }
    [Range(1, int.MaxValue)] public int TourId { get; set; }
    [Range(1, int.MaxValue)] public int EmployeeId { get; set; }
    [Required] public string Status { get; set; } = "новая";
    [Range(0.01, 10000000)] public decimal TotalPrice { get; set; }
}

public class RequestUpdate
{
    [Required] public string Status { get; set; } = "новая";
    [Range(0.01, 10000000)] public decimal TotalPrice { get; set; }
}

public class StatusChange
{
    [Required] public string Status { get; set; } = string.Empty;
}