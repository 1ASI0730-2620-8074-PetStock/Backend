using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace PetStock.API.Tests.Acceptance;

[Trait("Category", "Acceptance")]
public class WebServicesAcceptanceTests
{
    private static HttpClient CreateClient()
    {
        var baseUrl = Environment.GetEnvironmentVariable("PETSTOCK_API_URL") ?? "http://localhost:5238";
        return new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    private static async Task<string> SignUpAndSignInAsync(HttpClient client)
    {
        var email = $"test-{Guid.NewGuid():N}@petstock.pe";
        var password = "Test1234!";

        await client.PostAsJsonAsync("/api/v1/users", new
        {
            firstName = "Test",
            lastName = "Owner",
            email,
            password,
            phone = "999999999",
            role = "Owner"
        });

        var signInResponse = await client.PostAsJsonAsync("/api/v1/sessions", new { email, password });
        var session = await signInResponse.Content.ReadFromJsonAsync<SessionResponse>();
        return session!.Token;
    }

    [Fact]
    public async Task SignUp_NewStoreOwner_ReturnsCreated()
    {
        // Given a new store owner
        using var client = CreateClient();
        var request = new
        {
            firstName = "Test",
            lastName = "Owner",
            email = $"test-{Guid.NewGuid():N}@petstock.pe",
            password = "Test1234!",
            phone = "999999999",
            role = "Owner"
        };

        // When they sign up with valid data
        var response = await client.PostAsJsonAsync("/api/v1/users", request);

        // Then the API answers 201 Created
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task SignIn_RegisteredOwner_ReturnsCreatedWithToken()
    {
        // Given a registered owner
        using var client = CreateClient();
        var email = $"test-{Guid.NewGuid():N}@petstock.pe";
        var password = "Test1234!";
        await client.PostAsJsonAsync("/api/v1/users", new
        {
            firstName = "Test",
            lastName = "Owner",
            email,
            password,
            phone = "999999999",
            role = "Owner"
        });

        // When they sign in with the right password
        var response = await client.PostAsJsonAsync("/api/v1/sessions", new { email, password });

        // Then the API answers 201 with a token
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetProducts_SignedInOwnerWithToken_ReturnsOk()
    {
        // Given a signed-in owner
        using var client = CreateClient();
        var token = await SignUpAndSignInAsync(client);
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // When they request /api/v1/products with the token
        var response = await client.GetAsync("/api/v1/products");

        // Then the API answers 200
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task GetProducts_NoToken_ReturnsUnauthorized()
    {
        // Given no token
        using var client = CreateClient();

        // When someone requests /api/v1/products
        var response = await client.GetAsync("/api/v1/products");

        // Then the API answers 401
        // Nota: pasa solo cuando el trabajo de JWT del Integrante 2 esté en develop.
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_SignedInOwnerWithInvalidData_ReturnsBadRequest()
    {
        // Given a signed-in owner
        using var client = CreateClient();
        var token = await SignUpAndSignInAsync(client);
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token);

        // When they create a product with invalid data
        var response = await client.PostAsJsonAsync("/api/v1/products", new { name = "" });

        // Then the API answers 400
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private sealed record SessionResponse(int Id, int UserId, string Token, DateTimeOffset ExpiresAt);
}