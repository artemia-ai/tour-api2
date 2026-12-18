namespace TourApi.Api.Contracts.Auth;

public record LoginRequest(string Login, string Password);
public record LoginResponse(string AccessToken, string Role, string FullName);
public record MeResponse(int EmployeeId, string Login, string FullName, string Role);