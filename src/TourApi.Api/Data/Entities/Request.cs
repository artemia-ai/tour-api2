using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourApi.Api.Data.Entities;

[Table("request")]
public class Request
{
    [Key]
    [Column("request_id")]
    public int RequestId { get; set; }

    [Column("request_number")]
    public string RequestNumber { get; set; } = string.Empty;

    [Column("client_id")]
    public int ClientId { get; set; }

    [Column("tour_id")]
    public int TourId { get; set; }

    [Column("employee_id")]
    public int EmployeeId { get; set; }

    [Column("status")]
    public string Status { get; set; } = "новая";

    [Column("total_price")]
    public decimal TotalPrice { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    public Client? Client { get; set; }
    public Tour? Tour { get; set; }
    public Employee? Employee { get; set; }
}