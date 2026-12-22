using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using TourApi.Api.Contracts.Auth;
using Xunit;

namespace TourApi.Tests.Api;

public class AuthApiTests : IClassFixture<TestWebAppFactory>
{
    private readonly HttpClient _client;

    public AuthApiTests(TestWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact] // T-15: неверный пароль
    public async Task Login_WrongPassword_Returns401()
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("admin_01", "wrong_password_xyz"));
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact] // T-11: без токена
    public async Task Clients_WithoutToken_Returns401()
    {
        var resp = await _client.GetAsync("/api/clients");
        Assert.Equal(HttpStatusCode.Unauthorized, resp.StatusCode);
    }

    [Fact] // T-16: /api/auth/me с токеном
    public async Task Me_WithValidToken_Returns200AndRole()
    {
        // Получаем токен (логин/пароль зависят от твоих данных в БД)
        var loginResp = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest("admin_01", "secret123"));
        loginResp.EnsureSuccessStatusCode();
        var login = await loginResp.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(login);

        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", login!.AccessToken);

        var meResp = await _client.GetAsync("/api/auth/me");
        Assert.Equal(HttpStatusCode.OK, meResp.StatusCode);

        var body = await meResp.Content.ReadAsStringAsync();
        Assert.Contains("администратор", body);
    }
}