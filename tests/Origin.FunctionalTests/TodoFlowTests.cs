using System.Net;
using System.Net.Http.Json;
using FluentAssertions;
using Origin.API.Features.Authentication.Login;
using Origin.API.Features.Authentication.RegisterUser;
using Origin.API.Features.Todos.CreateTodo;
using Origin.API.Features.Todos.GetTodoById;
using Origin.API.Features.Todos.UpdateTodo;

namespace Origin.FunctionalTests;

/// <summary>
/// Drives the sample Todo feature over real HTTP against the running API. Every Todo
/// operation only requires the baseline "User" role (RequireUser policy), which every
/// self-registered account already has - unlike an admin-gated feature, no role
/// promotion is needed here.
/// </summary>
[Collection(OriginAppCollection.Name)]
public class TodoFlowTests(OriginAppFixture fixture)
{
    private HttpClient Client => fixture.HttpClient;

    private async Task<string> GetAccessTokenAsync()
    {
        var email = $"{Guid.NewGuid():N}@example.com";
        await Client.PostAsJsonAsync("/api/v1/auth/register", new RegisterUserRequest(email, "Passw0rd!", "Ada", "Lovelace"));
        var loginResponse = await Client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest(email, "Passw0rd!"));
        var login = (await loginResponse.Content.ReadFromJsonAsync<LoginResponse>())!;
        return login.AccessToken;
    }

    private async Task<HttpResponseMessage> SendAuthenticatedAsync(HttpMethod method, string url, object? body = null)
    {
        var token = await GetAccessTokenAsync();
        using var request = new HttpRequestMessage(method, url)
        {
            Content = body is null ? null : JsonContent.Create(body)
        };
        request.Headers.Authorization = new("Bearer", token);
        return await Client.SendAsync(request);
    }

    [Fact]
    public async Task CreateTodo_WithoutAuthentication_ReturnsUnauthorized()
    {
        using var anonymousRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/todos")
        {
            Content = JsonContent.Create(new CreateTodoRequest("Buy milk"))
        };

        var response = await Client.SendAsync(anonymousRequest);

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task CreateTodo_WithInvalidPayload_ReturnsBadRequest()
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Post, "/api/v1/todos", new CreateTodoRequest(""));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task FullTodoLifecycle_CreateGetUpdateDelete_Succeeds()
    {
        var token = await GetAccessTokenAsync();

        using var createRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/todos")
        {
            Content = JsonContent.Create(new CreateTodoRequest("Buy milk"))
        };
        createRequest.Headers.Authorization = new("Bearer", token);
        var createResponse = await Client.SendAsync(createRequest);
        createResponse.StatusCode.Should().Be(HttpStatusCode.Created);
        var created = (await createResponse.Content.ReadFromJsonAsync<CreateTodoResponse>())!;
        created.Title.Should().Be("Buy milk");
        created.IsCompleted.Should().BeFalse();

        using var getRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/todos/{created.Id}");
        getRequest.Headers.Authorization = new("Bearer", token);
        var getResponse = await Client.SendAsync(getRequest);
        getResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var fetched = (await getResponse.Content.ReadFromJsonAsync<GetTodoByIdResponse>())!;
        fetched.Title.Should().Be("Buy milk");

        using var updateRequest = new HttpRequestMessage(HttpMethod.Put, $"/api/v1/todos/{created.Id}")
        {
            Content = JsonContent.Create(new { Title = "Buy oat milk", IsCompleted = true })
        };
        updateRequest.Headers.Authorization = new("Bearer", token);
        var updateResponse = await Client.SendAsync(updateRequest);
        updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        var updated = (await updateResponse.Content.ReadFromJsonAsync<UpdateTodoResponse>())!;
        updated.Title.Should().Be("Buy oat milk");
        updated.IsCompleted.Should().BeTrue();

        using var deleteRequest = new HttpRequestMessage(HttpMethod.Delete, $"/api/v1/todos/{created.Id}");
        deleteRequest.Headers.Authorization = new("Bearer", token);
        var deleteResponse = await Client.SendAsync(deleteRequest);
        deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

        using var getAfterDeleteRequest = new HttpRequestMessage(HttpMethod.Get, $"/api/v1/todos/{created.Id}");
        getAfterDeleteRequest.Headers.Authorization = new("Bearer", token);
        var getAfterDelete = await Client.SendAsync(getAfterDeleteRequest);
        getAfterDelete.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task GetTodos_WithoutAuthentication_ReturnsUnauthorized()
    {
        var response = await Client.GetAsync("/api/v1/todos");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task GetTodos_WhenAuthenticated_ReturnsOkWithPagedList()
    {
        var response = await SendAuthenticatedAsync(HttpMethod.Get, "/api/v1/todos");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }
}
