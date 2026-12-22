using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourApi.Api.Data;

namespace TourApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ReportsController(AppDbContext db) : ControllerBase
{
    // РћС‚С‡С‘С‚ 1: COUNT Р·Р°СЏРІРѕРє РїРѕ РєР»РёРµРЅС‚Р°Рј
    [HttpGet("client-requests")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult> ClientRequests([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var q = db.Requests.AsQueryable();
        if (from.HasValue) q = q.Where(r => r.CreatedAt >= from.Value);
        if (to.HasValue) q = q.Where(r => r.CreatedAt <= to.Value);

        var data = await q
            .Join(db.Clients, r => r.ClientId, c => c.ClientId, (r, c) => new { r, c })
            .GroupBy(x => new { x.c.ClientId, x.c.FullName, x.c.Phone })
            .Select(g => new
            {
                ClientId = g.Key.ClientId,
                ClientName = g.Key.FullName,
                Phone = g.Key.Phone,
                TotalRequests = g.Count()
            })
            .ToListAsync();

        return Ok(data);
    }

    // РћС‚С‡С‘С‚ 2: SUM РїСЂРѕРґР°Р¶ РїРѕ СЃРѕС‚СЂСѓРґРЅРёРєР°Рј
    [HttpGet("employee-sales")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult> EmployeeSales([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var q = db.Requests.Where(r => r.Status == "РІ СЂР°Р±РѕС‚Рµ" || r.Status == "Р·Р°Р±СЂРѕРЅРёСЂРѕРІР°РЅР°");
        if (from.HasValue) q = q.Where(r => r.CreatedAt >= from.Value);
        if (to.HasValue) q = q.Where(r => r.CreatedAt <= to.Value);

        var data = await q
            .Join(db.Employees, r => r.EmployeeId, e => e.EmployeeId, (r, e) => new { r, e })
            .GroupBy(x => new { x.e.EmployeeId, x.e.FullName })
            .Select(g => new
            {
                EmployeeId = g.Key.EmployeeId,
                EmployeeName = g.Key.FullName,
                TotalSalesAmount = g.Sum(x => x.r.TotalPrice)
            })
            .ToListAsync();

        return Ok(data);
    }

    // РћС‚С‡С‘С‚ 3: AVG С†РµРЅС‹ С‚СѓСЂРѕРІ РїРѕ РЅР°РїСЂР°РІР»РµРЅРёСЏРј
    [HttpGet("avg-tour-price")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult> AvgTourPrice()
    {
        var data = await db.Tours
            .GroupBy(t => t.Destination)
            .Select(g => new
            {
                Destination = g.Key,
                TotalTours = g.Count(),
                AveragePrice = g.Average(t => t.Price)
            })
            .ToListAsync();

        return Ok(data);
    }

    // РћС‚С‡С‘С‚ 4: MAX С‡РµРє РїРѕ СЃРѕС‚СЂСѓРґРЅРёРєСѓ
    [HttpGet("max-request-employee")]
    [Authorize(Roles = "РјРµРЅРµРґР¶РµСЂ,Р°РґРјРёРЅРёСЃС‚СЂР°С‚РѕСЂ")]
    public async Task<ActionResult> MaxRequestEmployee()
    {
        var data = await db.Requests
            .Join(db.Employees, r => r.EmployeeId, e => e.EmployeeId, (r, e) => new { r, e })
            .GroupBy(x => new { x.e.EmployeeId, x.e.FullName })
            .Select(g => new
            {
                EmployeeId = g.Key.EmployeeId,
                EmployeeName = g.Key.FullName,
                MaxRequestPrice = g.Max(x => x.r.TotalPrice)
            })
            .ToListAsync();

        return Ok(data);
    }
}
