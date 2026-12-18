using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourApi.Api.Data.Entities;

[Table("tour")]
public class Tour
{
    [Key]
    [Column("tour_id")]
    public int TourId { get; set; }

    [Column("tour_code")]
    public string TourCode { get; set; } = string.Empty;

    [Column("destination")]
    public string Destination { get; set; } = string.Empty;

    [Column("description")]
    public string Description { get; set; } = string.Empty;

    [Column("price")]
    public decimal Price { get; set; }

    [Column("start_date")]
    public DateOnly StartDate { get; set; }

    [Column("end_date")]
    public DateOnly EndDate { get; set; }

    public List<Request> Requests { get; set; } = new();
}