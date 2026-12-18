using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourApi.Api.Contracts;
using TourApi.Api.Data;
using TourApi.Api.Data.Entities;
using System.Security.Cryptography;
using System.Text;

namespace TourApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmployeesController(AppDbContext db) : ControllerBase
{
    private static string Hash(string password)
        => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(password)));

    [HttpGet]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? search,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var q = db.Employees.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
            q = q.Where(e => e.FullName.Contains(search) || e.Login.Contains(search));

        var total = await q.CountAsync();
        var items = await q.OrderBy(e => e.EmployeeId)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(e => new EmployeeResponse(e.EmployeeId, e.Login, e.FullName, e.Role))
            .ToListAsync();

        return Ok(new { items, total, page, pageSize });
    }

    [HttpGet("{id:int}")]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<EmployeeResponse>> GetById(int id)
    {
        var e = await db.Employees.FindAsync(id);
        return e is null ? NotFound()
            : Ok(new EmployeeResponse(e.EmployeeId, e.Login, e.FullName, e.Role));
    }

    [HttpPost]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<EmployeeResponse>> Create([FromBody] EmployeeRequest req)
    {
        if (await db.Employees.AnyAsync(e => e.Login == req.Login))
            return Conflict("Р›РѕРіРёРЅ СѓР¶Рµ РёСЃРїРѕР»СЊР·СѓРµС‚СЃСЏ");

        var e = new Employee
        {
            Login = req.Login,
            PasswordHash = Hash(req.Password),
            FullName = req.FullName,
            Role = req.Role
        };
        db.Employees.Add(e);
        await db.SaveChangesAsync();

        return CreatedAtAction(nameof(GetById), new { id = e.EmployeeId },
            new EmployeeResponse(e.EmployeeId, e.Login, e.FullName, e.Role));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult<EmployeeResponse>> Update(int id, [FromBody] EmployeeRequest req)
    {
        var e = await db.Employees.FindAsync(id);
        if (e is null) return NotFound();

        e.Login = req.Login;
        e.FullName = req.FullName;
        e.Role = req.Role;
        if (!string.IsNullOrEmpty(req.Password))
            e.PasswordHash = Hash(req.Password);

        await db.SaveChangesAsync();
        return Ok(new EmployeeResponse(e.EmployeeId, e.Login, e.FullName, e.Role));
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<IActionResult> Delete(int id)
    {
        var e = await db.Employees.FindAsync(id);
        if (e is null) return NotFound();

        if (await db.Requests.AnyAsync(r => r.EmployeeId == id))
            return Conflict("РќРµР»СЊР·СЏ СѓРґР°Р»РёС‚СЊ СЃРѕС‚СЂСѓРґРЅРёРєР°: РµСЃС‚СЊ СЃРІСЏР·Р°РЅРЅС‹Рµ Р·Р°СЏРІРєРё");

        db.Employees.Remove(e);
        await db.SaveChangesAsync();
        return NoContent();
    }
}
