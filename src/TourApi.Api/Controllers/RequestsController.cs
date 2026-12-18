using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourApi.Api.Contracts;
using TourApi.Api.Data;
using TourApi.Api.Data.Entities;

namespace TourApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RequestsController(AppDbContext db) : ControllerBase
{
    private static readonly string[] AllowedStatuses =
        { "РЅРѕРІР°СЏ", "РІ СЂР°Р±РѕС‚Рµ", "Р·Р°Р±СЂРѕРЅРёСЂРѕРІР°РЅР°", "РѕС‚РєР°Р·" };

    [HttpGet]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? status,
        [FromQuery] int? clientId,
        [FromQuery] int? employeeId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.Requests.AsQueryable();
        if (!string.IsNullOrWhiteSpace(status)) q = q.Where(r => r.Status == status);
        if (clientId.HasValue) q = q.Where(r => r.ClientId == clientId.Value);
        if (employeeId.HasValue) q = q.Where(r => r.EmployeeId == employeeId.Value);
        if (from.HasValue) q = q.Where(r => r.CreatedAt >= from.Value);
        if (to.HasValue) q = q.Where(r => r.CreatedAt <= to.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(r => r.RequestId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(r => new RequestResponse(r.RequestId, r.RequestNumber, r.ClientId,
                r.TourId, r.EmployeeId, r.Status, r.TotalPrice, r.CreatedAt))
            .ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<RequestResponse>> GetById(int id)
    {
        var r = await db.Requests.FindAsync(id);
        return r is null ? NotFound()
            : Ok(new RequestResponse(r.RequestId, r.RequestNumber, r.ClientId,
                r.TourId, r.EmployeeId, r.Status, r.TotalPrice, r.CreatedAt));
    }

    [HttpPost]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<RequestResponse>> Create([FromBody] RequestCreate req)
    {
        if (!AllowedStatuses.Contains(req.Status))
            return BadRequest("РќРµРґРѕРїСѓСЃС‚РёРјС‹Р№ СЃС‚Р°С‚СѓСЃ");

        if (!await db.Clients.AnyAsync(c => c.ClientId == req.ClientId))
            return NotFound("РљР»РёРµРЅС‚ РЅРµ РЅР°Р№РґРµРЅ");
        if (!await db.Tours.AnyAsync(t => t.TourId == req.TourId))
            return NotFound("РўСѓСЂ РЅРµ РЅР°Р№РґРµРЅ");
        if (!await db.Employees.AnyAsync(e => e.EmployeeId == req.EmployeeId))
            return NotFound("РЎРѕС‚СЂСѓРґРЅРёРє РЅРµ РЅР°Р№РґРµРЅ");

        // Р“РµРЅРµСЂР°С†РёСЏ РЅРѕРјРµСЂР° Р·Р°СЏРІРєРё (Р°РЅР°Р»РѕРі fn_generate_new_request_id)
        var maxId = await db.Requests.MaxAsync(r => (int?)r.RequestId) ?? 0;
        var nextNumber = $"REQ-{(maxId + 1):D8}";

        var r = new Request
        {
            RequestNumber = nextNumber,
            ClientId = req.ClientId,
            TourId = req.TourId,
            EmployeeId = req.EmployeeId,
            Status = req.Status,
            TotalPrice = req.TotalPrice
        };
        db.Requests.Add(r);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = r.RequestId },
            new RequestResponse(r.RequestId, r.RequestNumber, r.ClientId,
                r.TourId, r.EmployeeId, r.Status, r.TotalPrice, r.CreatedAt));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<RequestResponse>> Update(int id, [FromBody] RequestUpdate req)
    {
        var r = await db.Requests.FindAsync(id);
        if (r is null) return NotFound();
        if (!AllowedStatuses.Contains(req.Status))
            return BadRequest("РќРµРґРѕРїСѓСЃС‚РёРјС‹Р№ СЃС‚Р°С‚СѓСЃ");

        r.Status = req.Status;
        r.TotalPrice = req.TotalPrice;
        await db.SaveChangesAsync();

        return Ok(new RequestResponse(r.RequestId, r.RequestNumber, r.ClientId,
            r.TourId, r.EmployeeId, r.Status, r.TotalPrice, r.CreatedAt));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<IActionResult> Delete(int id)
    {
        var r = await db.Requests.FindAsync(id);
        if (r is null) return NotFound();
        db.Requests.Remove(r);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPost("{id:int}/status")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<RequestResponse>> ChangeStatus(int id, [FromBody] StatusChange req)
    {
        var r = await db.Requests.FindAsync(id);
        if (r is null) return NotFound();
        if (!AllowedStatuses.Contains(req.Status))
            return BadRequest("РќРµРґРѕРїСѓСЃС‚РёРјС‹Р№ СЃС‚Р°С‚СѓСЃ");

        r.Status = req.Status;
        await db.SaveChangesAsync();

        return Ok(new RequestResponse(r.RequestId, r.RequestNumber, r.ClientId,
            r.TourId, r.EmployeeId, r.Status, r.TotalPrice, r.CreatedAt));
    }
}
