using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourApi.Api.Data.Entities;

[Table("client")]
public class Client
{
    [Key]
    [Column("client_id")]
    public int ClientId { get; set; }

    [Column("phone")]
    public string Phone { get; set; } = string.Empty;

    [Column("full_name")]
    public string FullName { get; set; } = string.Empty;

    [Column("email")]
    public string? Email { get; set; }

    [Column("created_at")]
    public DateTime? CreatedAt { get; set; }

    public List<Request> Requests { get; set; } = new();
}