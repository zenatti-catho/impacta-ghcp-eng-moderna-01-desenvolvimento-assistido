using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TrainingCatalog.Api.Tests;

// Cada teste usa sua própria WebApplicationFactory, mesma convenção de ListTrainingsTests.
public class GetTrainingByIdTests
{
    [Fact]
    public async Task Get_WithExistingId_ReturnsOkWithMatchingTraining()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var created = new { title = "Treinamento D", description = "Descrição D", startDate = "2026-12-25", durationHours = 3 };
        var createResponse = await client.PostAsJsonAsync("/api/trainings", created);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var createdBody = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = createdBody.GetProperty("id").GetString();

        var getResponse = await client.GetAsync($"/api/trainings/{id}");

        Assert.Equal(HttpStatusCode.OK, getResponse.StatusCode);

        var trainingBody = await getResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(id, trainingBody.GetProperty("id").GetString());
        Assert.Equal("Treinamento D", trainingBody.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Get_WithNonExistingId_ReturnsNotFound()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync($"/api/trainings/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
