using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Api.Data;
using Xunit;

namespace TaskManager.Api.Tests;

public sealed class TaskManagerApiSmokeTests
{
    [Fact]
    public async Task ApiStartsAndDatabaseCanConnect()
    {
        using var factory = new TaskManagerApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        using var scope = factory.Services.CreateScope();
        var database = scope.ServiceProvider.GetRequiredService<TaskManagerDbContext>();
        Assert.True(await database.Database.CanConnectAsync());
    }

    [Fact]
    public async Task OpenApiDocumentContainsHealthEndpoint()
    {
        using var factory = new TaskManagerApiFactory();
        using var client = factory.CreateClient();

        using var document = await client.GetFromJsonAsync<JsonDocument>("/openapi/v1.json");

        Assert.NotNull(document);
        Assert.True(document.RootElement
            .GetProperty("paths")
            .TryGetProperty("/health", out _));
    }

    [Fact]
    public async Task UnknownRouteReturnsProblemDetails()
    {
        using var factory = new TaskManagerApiFactory();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/unknown-route");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }
}
