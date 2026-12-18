using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TourApi.Api.Data.Entities;

[Table("action_history")]
public class ActionHistory
{
    [Key]
    [Column("history_id")]
    public int HistoryId { get; set; }

    [Column("action_uuid")]
    public string ActionUuid { get; set; } = string.Empty;

    [Column("request_id")]
    public int? RequestId { get; set; }

    [Column("action_type")]
    public string ActionType { get; set; } = string.Empty;

    [Column("table_name")]
    public string TableName { get; set; } = string.Empty;

    [Column("action_date")]
    public DateTime? ActionDate { get; set; }

    [Column("old_value")]
    public string? OldValue { get; set; }

    [Column("new_value")]
    public string? NewValue { get; set; }
}