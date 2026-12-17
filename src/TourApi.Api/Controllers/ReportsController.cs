using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TourApi.Api.Data;

namespace TourApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportsController(AppDbContext db) : ControllerBase
{
    // Отчёт 1: COUNT заявок по клиентам
    [HttpGet("client-requests")]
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

    // Отчёт 2: SUM продаж по сотрудникам
    [HttpGet("employee-sales")]
    public async Task<ActionResult> EmployeeSales([FromQuery] DateTime? from, [FromQuery] DateTime? to)
    {
        var q = db.Requests.Where(r => r.Status == "в работе" || r.Status == "забронирована");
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

    // Отчёт 3: AVG цены туров по направлениям
    [HttpGet("avg-tour-price")]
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

    // Отчёт 4: MAX чек по сотруднику
    [HttpGet("max-request-employee")]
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