using System.Net;
using System.Net.Http.Json;
using XXXYYYZZZ.Shared.Auth;
using Microsoft.AspNetCore.Mvc.Testing;

namespace XXXYYYZZZ.Api.Tests;

public sealed class AuthEndpointsTests : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthEndpointsTests(CustomWebApplicationFactory factory)
    {
        _client = factory.CreateClient(new WebApplicationFactoryClientOptions
        {
            AllowAutoRedirect = false
        });
    }

    [Fact]
    public async Task Me_ReturnsAnonymousState_WhenNotAuthenticated()
    {
        var response = await _client.GetFromJsonAsync<CurrentUserResponse>("/api/auth/me");

        Assert.NotNull(response);
        Assert.False(response!.IsAuthenticated);
    }

    [Fact]
    public async Task Login_SetsCookie_AndMeReturnsAuthenticatedUser()
    {
        var loginResponse = await _client.PostAsJsonAsync("/api/auth/login", new LoginRequest
        {
            UserNameOrEmail = "stefan@meyer-luenen.de",
            Password = "Test123!Aa"
        });

        Assert.Equal(HttpStatusCode.OK, loginResponse.StatusCode);

        var meResponse = await _client.GetFromJsonAsync<CurrentUserResponse>("/api/auth/me");

        Assert.NotNull(meResponse);
        Assert.True(meResponse!.IsAuthenticated);
        Assert.Contains("Admin", meResponse.Roles);
    }
}
