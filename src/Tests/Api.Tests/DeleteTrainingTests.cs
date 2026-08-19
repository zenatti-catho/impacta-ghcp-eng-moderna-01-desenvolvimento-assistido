using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TrainingCatalog.Api.Tests;

// Cada teste usa sua própria WebApplicationFactory, mesma convenção dos demais testes deste projeto.
public class DeleteTrainingTests
{
    [Fact]
    public async Task Delete_WithExistingId_ReturnsNoContentAndRemovesTraining()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var created = new { title = "Treinamento J", description = "Descrição J", startDate = "2027-02-01", durationHours = 2 };
        var createResponse = await client.PostAsJsonAsync("/api/trainings", created);
        var createdBody = await createResponse.Content.ReadFromJsonAsync<JsonElement>();
        var id = createdBody.GetProperty("id").GetString();

        var deleteResponse = await client.DeleteAsync($"/api/trainings/{id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await client.GetAsync($"/api/trainings/{id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task Delete_WithNonExistingId_ReturnsNotFound()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.DeleteAsync($"/api/trainings/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
