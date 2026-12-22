using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TourApi.Api.Contracts.Auth;
using TourApi.Api.Data;
using TourApi.Api.Data.Entities;
using TourApi.Api.Services;

namespace TourApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController(AppDbContext db, JwtTokenService jwt) : ControllerBase
{
    private readonly PasswordHasher<Employee> _hasher = new();

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest req)
    {
        var user = await db.Employees.FirstOrDefaultAsync(e => e.Login == req.Login);
        if (user is null) return Unauthorized();

        var verify = _hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);
        if (verify == PasswordVerificationResult.Failed) return Unauthorized();

        if (!user.IsActive) return Unauthorized();

        var token = jwt.Generate(user);
        return Ok(new LoginResponse(token, user.Role, user.FullName));
    }

    [HttpGet("me")]
    [Authorize]
    public async Task<ActionResult<MeResponse>> Me()
    {
        var idClaim = User.FindFirst("userId")?.Value;
        if (!int.TryParse(idClaim, out var id)) return Unauthorized();

        var user = await db.Employees.FindAsync(id);
        if (user is null) return Unauthorized();

        return Ok(new MeResponse(user.EmployeeId, user.Login, user.FullName, user.Role));
    }
}