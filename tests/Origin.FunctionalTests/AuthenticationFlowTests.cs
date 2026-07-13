using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Origin.API.Features.Authentication.GetCurrentUser;
using Origin.API.Features.Authentication.Login;
using Origin.API.Features.Authentication.Logout;
using Origin.API.Features.Authentication.RefreshToken;
using Origin.API.Features.Authentication.RegisterUser;

namespace Origin.FunctionalTests;

[Collection(OriginAppCollection.Name)]
public class AuthenticationFlowTests(OriginAppFixture fixture)
{
    private HttpClient Client => fixture.HttpClient;

    private static string UniqueEmail() => $"{Guid.NewGuid():N}@example.com";

    [Fact]
    public async Task Register_WithNewEmail_Returns200AndUserProfile()
    {
        var response = await Client.PostAsJsonAsync("/api/v1/auth/register", new RegisterUserRequest(
            UniqueEmail(), "Passw0rd!", "Ada", "Lovelace"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<RegisterUserResponse>();
        body!.FirstName.Should().Be("Ada");
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ReturnsConflict()
    {
        var email = UniqueEmail();
        await Client.PostAsJsonAsync("/api/v1/auth/register", new RegisterUserRequest(email, "Passw0rd!", "Ada", "Lovelace"));

        var response = await Client.PostAsJsonAsync("/api/v1/auth/register", new RegisterUserRequest(email, "Passw0rd!", "Ada", "Lovelace"));

        response.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Register_WithInvalidPayload_ReturnsBadRequestWithValidationErrors()
    {
        var response = await Client.PostAsJsonAsync("/api/v1/auth/register", new RegisterUserRequest("not-an-email", "", "", ""));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task FullAuthFlow_RegisterLoginMeRefreshLogout_Succeeds()
    {
        var email = UniqueEmail();
        await Client.PostAsJsonAsync("/api/v1/auth/register", new RegisterUserRequest(email, "Passw0rd!", "Ada", "Lovelace"));

        var loginResponse = await Client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(email, "Passw0rd!"));
        loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var login = (await loginResponse.Content.ReadFromJsonAsync<LoginResponse>())!;

        using var authedRequest = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/me");
        authedRequest.Headers.Authorization = new("Bearer", login.AccessToken);
        var meResponse = await Client.SendAsync(authedRequest);
        meResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var me = (await meResponse.Content.ReadFromJsonAsync<GetCurrentUserResponse>())!;
        me.Email.Should().Be(email);

        var refreshResponse = await Client.PostAsJsonAsync("/api/v1/auth/refresh", new RefreshTokenRequest(login.RefreshToken));
        refreshResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var refreshed = (await refreshResponse.Content.ReadFromJsonAsync<RefreshTokenResponse>())!;
        refreshed.AccessToken.Should().NotBeNullOrWhiteSpace();

        using var logoutRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/logout");
        logoutRequest.Headers.Authorization = new("Bearer", refreshed.AccessToken);
        var logoutResponse = await Client.SendAsync(logoutRequest);
        logoutResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        // The refresh token issued before logout is now invalid - security stamp rotated.
        var refreshAfterLogout = await Client.PostAsJsonAsync("/api/v1/auth/refresh", new RefreshTokenRequest(refreshed.RefreshToken));
        refreshAfterLogout.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Login_WithWrongPassword_ReturnsUnauthorized()
    {
        var email = UniqueEmail();
        await Client.PostAsJsonAsync("/api/v1/auth/register", new RegisterUserRequest(email, "Passw0rd!", "Ada", "Lovelace"));

        var response = await Client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(email, "WrongPassword!"));

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetCurrentUser_WithoutToken_ReturnsUnauthorized()
    {
        var response = await Client.GetAsync("/api/v1/auth/me");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }
}
