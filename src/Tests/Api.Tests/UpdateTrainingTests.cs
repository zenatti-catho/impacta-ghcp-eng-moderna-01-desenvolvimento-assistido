using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TrainingCatalog.Api.Tests;

// Cada teste usa sua própria WebApplicationFactory, mesma convenção dos demais testes deste projeto.
public class UpdateTrainingTests
{
    [Fact]
    public async Task Put_WithValidData_ReturnsOkWithUpdatedTraining()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var created = new { title = "Treinamento E", description = "Descrição E", startDate = "2027-01-05", durationHours = 2 };
        var createResponse = await client.PostAsJsonAsync("/api/trainings", created);
        var createdBody = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = createdBody.GetProperty("id").GetString();

        var updated = new { title = "Treinamento E - revisado", description = "Descrição E revisada", startDate = "2027-01-06", durationHours = 4 };
        var putResponse = await client.PutAsJsonAsync($"/api/trainings/{id}", updated);

        Assert.Equal(HttpStatusCode.OK, putResponse.StatusCode);

        var body = await putResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(id, body.GetProperty("id").GetString());
        Assert.Equal("Treinamento E - revisado", body.GetProperty("title").GetString());
        Assert.Equal(4, body.GetProperty("durationHours").GetInt32());
    }

    [Fact]
    public async Task Put_WithInvalidData_ReturnsBadRequest()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var created = new { title = "Treinamento F", description = "Descrição F", startDate = "2027-01-10", durationHours = 2 };
        var createResponse = await client.PostAsJsonAsync("/api/trainings", created);
        var createdBody = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = createdBody.GetProperty("id").GetString();

        var invalid = new { title = "", description = "Descrição F", startDate = "2027-01-10", durationHours = 2 };
        var putResponse = await client.PutAsJsonAsync($"/api/trainings/{id}", invalid);

        Assert.Equal(HttpStatusCode.BadRequest, putResponse.StatusCode);

        var body = await putResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("errors").GetProperty("title").GetArrayLength() > 0);
    }

    [Fact]
    public async Task Put_WithNonExistingId_ReturnsNotFound()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var valid = new { title = "Treinamento G", description = "Descrição G", startDate = "2027-01-15", durationHours = 2 };
        var putResponse = await client.PutAsJsonAsync($"/api/trainings/{Guid.NewGuid()}", valid);

        Assert.Equal(HttpStatusCode.NotFound, putResponse.StatusCode);
    }

    [Fact]
    public async Task Put_WithStartDateUsedByAnotherTraining_ReturnsConflict()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var first = new { title = "Treinamento H", description = "Descrição H", startDate = "2027-01-20", durationHours = 2 };
        await client.PostAsJsonAsync("/api/trainings", first);

        var second = new { title = "Treinamento I", description = "Descrição I", startDate = "2027-01-21", durationHours = 2 };
        var secondResponse = await client.PostAsJsonAsync("/api/trainings", second);
        var secondBody = await secondResponse.Content.ReadFromJsonAsync<JsonElement>();
        var secondId = secondBody.GetProperty("id").GetString();

        var update = new { title = "Treinamento I", description = "Descrição I", startDate = "2027-01-20", durationHours = 2 };
        var putResponse = await client.PutAsJsonAsync($"/api/trainings/{secondId}", update);

        Assert.Equal(HttpStatusCode.Conflict, putResponse.StatusCode);

        var body = await putResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.True(body.GetProperty("errors").GetProperty("startDate").GetArrayLength() > 0);
    }
}
