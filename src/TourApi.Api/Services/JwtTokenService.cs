using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using TourApi.Api.Data.Entities;

namespace TourApi.Api.Services;

public class JwtTokenService
{
    private readonly string _secret = Environment.GetEnvironmentVariable("JWT_SECRET")!;
    private readonly string _issuer = Environment.GetEnvironmentVariable("JWT_ISSUER")!;
    private readonly string _audience = Environment.GetEnvironmentVariable("JWT_AUDIENCE")!;
    private readonly int _expiresMinutes =
        int.Parse(Environment.GetEnvironmentVariable("JWT_EXPIRES_MINUTES") ?? "60");

    public string Generate(Employee employee)
    {
        var claims = new[]
        {
            new Claim("userId", employee.EmployeeId.ToString()),
            new Claim("login", employee.Login),
            new Claim(ClaimTypes.Role, employee.Role),
            new Claim(ClaimTypes.Name, employee.FullName)
        };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var token = new JwtSecurityToken(
            issuer: _issuer,
            audience: _audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_expiresMinutes),
            signingCredentials: creds);

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}