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
public class ToursController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? destination,
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.Tours.AsQueryable();
        if (!string.IsNullOrWhiteSpace(destination))
            q = q.Where(t => t.Destination.Contains(destination));
        if (from.HasValue) q = q.Where(t => t.StartDate >= from.Value);
        if (to.HasValue) q = q.Where(t => t.EndDate <= to.Value);

        var total = await q.CountAsync();
        var items = await q.OrderBy(t => t.TourId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(t => new TourResponse(t.TourId, t.TourCode, t.Destination, t.Description,
                t.Price, t.StartDate, t.EndDate))
            .ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<TourResponse>> GetById(int id)
    {
        var t = await db.Tours.FindAsync(id);
        return t is null ? NotFound()
            : Ok(new TourResponse(t.TourId, t.TourCode, t.Destination, t.Description,
                t.Price, t.StartDate, t.EndDate));
    }

    [HttpPost]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<TourResponse>> Create([FromBody] TourRequest req)
    {
        if (req.EndDate <= req.StartDate)
            return BadRequest("endDate РґРѕР»Р¶РЅРѕ Р±С‹С‚СЊ Р±РѕР»СЊС€Рµ startDate");

        if (await db.Tours.AnyAsync(t => t.TourCode == req.TourCode))
            return Conflict("РљРѕРґ С‚СѓСЂР° СѓР¶Рµ СЃСѓС‰РµСЃС‚РІСѓРµС‚");

        var t = new Tour
        {
            TourCode = req.TourCode, Destination = req.Destination,
            Description = req.Description, Price = req.Price,
            StartDate = req.StartDate, EndDate = req.EndDate
        };
        db.Tours.Add(t);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = t.TourId },
            new TourResponse(t.TourId, t.TourCode, t.Destination, t.Description,
                t.Price, t.StartDate, t.EndDate));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<TourResponse>> Update(int id, [FromBody] TourRequest req)
    {
        var t = await db.Tours.FindAsync(id);
        if (t is null) return NotFound();
        if (req.EndDate <= req.StartDate)
            return BadRequest("endDate РґРѕР»Р¶РЅРѕ Р±С‹С‚СЊ Р±РѕР»СЊС€Рµ startDate");

        t.TourCode = req.TourCode;
        t.Destination = req.Destination;
        t.Description = req.Description;
        t.Price = req.Price;
        t.StartDate = req.StartDate;
        t.EndDate = req.EndDate;
        await db.SaveChangesAsync();

        return Ok(new TourResponse(t.TourId, t.TourCode, t.Destination, t.Description,
            t.Price, t.StartDate, t.EndDate));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<IActionResult> Delete(int id)
    {
        var t = await db.Tours.FindAsync(id);
        if (t is null) return NotFound();
        db.Tours.Remove(t);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
