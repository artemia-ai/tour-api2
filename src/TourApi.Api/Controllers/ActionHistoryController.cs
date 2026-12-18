using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourApi.Api.Data;


namespace TourApi.Api.Controllers;

[ApiController]
[Route("api/action-history")]
[Authorize]
public class ActionHistoryController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? actionType,
        [FromQuery] string? tableName,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.ActionHistories.AsQueryable();
        if (!string.IsNullOrWhiteSpace(actionType)) q = q.Where(a => a.ActionType == actionType);
        if (!string.IsNullOrWhiteSpace(tableName)) q = q.Where(a => a.TableName == tableName);
        if (from.HasValue) q = q.Where(a => a.ActionDate >= from.Value);
        if (to.HasValue) q = q.Where(a => a.ActionDate <= to.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(a => a.HistoryId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(a => new
            {
                a.HistoryId, a.ActionUuid, a.RequestId, a.ActionType,
                a.TableName, a.ActionDate, a.OldValue, a.NewValue
            })
            .ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }
}
