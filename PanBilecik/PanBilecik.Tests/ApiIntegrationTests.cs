using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using PanBilecik.Controllers;

namespace PanBilecik.Tests;

public class ApiIntegrationTests
    : IClassFixture<WebApplicationFactory<HealthController>>
{
    private readonly HttpClient _client;

    public ApiIntegrationTests(
        WebApplicationFactory<HealthController> factory)
    {
        _client = factory.CreateClient(
            new WebApplicationFactoryClientOptions
            {
                BaseAddress = new Uri("https://localhost"),
                AllowAutoRedirect = false
            });
    }

    [Fact]
    public async Task HealthEndpoint_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/health");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var json = JsonDocument.Parse(
            await response.Content.ReadAsStringAsync());

        Assert.Equal(
            "ok",
            json.RootElement.GetProperty("status").GetString());
    }
}
