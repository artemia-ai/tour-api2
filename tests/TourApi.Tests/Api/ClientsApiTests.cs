using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using TourApi.Api.Contracts;
using TourApi.Api.Contracts.Auth;
using Xunit;

namespace TourApi.Tests.Api;

public class ClientsApiTests : IClassFixture<TestWebAppFactory>
{
    private readonly HttpClient _client;

    public ClientsApiTests(TestWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    private async Task<string> GetTokenAsync(string login, string password)
    {
        var resp = await _client.PostAsJsonAsync("/api/auth/login",
            new LoginRequest(login, password));
        resp.EnsureSuccessStatusCode();
        var data = await resp.Content.ReadFromJsonAsync<LoginResponse>();
        return data!.AccessToken;
    }

    [Fact] // T-10: ошибка валидации
    public async Task CreateClient_InvalidBody_Returns400()
    {
        var token = await GetTokenAsync("admin_01", "secret123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await _client.PostAsJsonAsync("/api/clients",
            new ClientRequest { Phone = "", FullName = "" });
        Assert.Equal(HttpStatusCode.BadRequest, resp.StatusCode);
    }

    [Fact] // T-13: несуществующая запись
    public async Task GetClient_NotFound_Returns404()
    {
        var token = await GetTokenAsync("admin_01", "secret123");
        _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var resp = await _client.GetAsync("/api/clients/999999");
        Assert.Equal(HttpStatusCode.NotFound, resp.StatusCode);
    }
}