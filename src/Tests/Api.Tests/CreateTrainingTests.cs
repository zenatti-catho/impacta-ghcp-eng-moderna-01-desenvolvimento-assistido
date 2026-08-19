using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TrainingCatalog.Api.Tests;

public class CreateTrainingTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public CreateTrainingTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Post_WithDuplicateStartDate_ReturnsConflict()
    {
        var startDate = "2026-10-01";

        var first = new { title = "Treinamento A", description = "Descrição A", startDate, durationHours = 4 };
        var firstResponse = await _client.PostAsJsonAsync("/api/trainings", first);
        Assert.Equal(HttpStatusCode.Created, firstResponse.StatusCode);

        var second = new { title = "Treinamento B", description = "Descrição B", startDate, durationHours = 6 };
        var secondResponse = await _client.PostAsJsonAsync("/api/trainings", second);

        Assert.Equal(HttpStatusCode.Conflict, secondResponse.StatusCode);

        var body = await secondResponse.Content.ReadFromJsonAsync<JsonElement>();
        var startDateErrors = body.GetProperty("errors").GetProperty("startDate");
        Assert.True(startDateErrors.GetArrayLength() > 0);
    }
}
