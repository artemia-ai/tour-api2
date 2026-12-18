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
public class ClientsController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.Clients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(c => c.FullName.Contains(search)
                          || c.Phone.Contains(search)
                          || (c.Email != null && c.Email.Contains(search)));

        var total = await q.CountAsync();
        var items = await q.OrderBy(c => c.ClientId)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ClientResponse(c.ClientId, c.Phone, c.FullName, c.Email, c.CreatedAt))
            .ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<ClientResponse>> GetById(int id)
    {
        var c = await db.Clients.FindAsync(id);
        return c is null
            ? NotFound()
            : Ok(new ClientResponse(c.ClientId, c.Phone, c.FullName, c.Email, c.CreatedAt));
    }

    [HttpPost]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<ClientResponse>> Create([FromBody] ClientRequest req)
    {
        if (await db.Clients.AnyAsync(c => c.Phone == req.Phone))
            return Conflict("РўРµР»РµС„РѕРЅ СѓР¶Рµ РёСЃРїРѕР»СЊР·СѓРµС‚СЃСЏ");

        var c = new Client { Phone = req.Phone, FullName = req.FullName, Email = req.Email };
        db.Clients.Add(c);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = c.ClientId },
            new ClientResponse(c.ClientId, c.Phone, c.FullName, c.Email, c.CreatedAt));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<ClientResponse>> Update(int id, [FromBody] ClientRequest req)
    {
        var c = await db.Clients.FindAsync(id);
        if (c is null) return NotFound();

        c.Phone = req.Phone;
        c.FullName = req.FullName;
        c.Email = req.Email;
        await db.SaveChangesAsync();

        return Ok(new ClientResponse(c.ClientId, c.Phone, c.FullName, c.Email, c.CreatedAt));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<IActionResult> Delete(int id)
    {
        var c = await db.Clients.FindAsync(id);
        if (c is null) return NotFound();

        db.Clients.Remove(c);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
