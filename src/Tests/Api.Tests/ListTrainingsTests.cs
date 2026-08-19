using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace TrainingCatalog.Api.Tests;

// Cada teste usa sua própria WebApplicationFactory para garantir um catálogo isolado,
// já que o repositório em memória é um singleton por instância da aplicação.
public class ListTrainingsTests
{
    [Fact]
    public async Task Get_WithEmptyCatalog_ReturnsOkWithEmptyCollection()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/api/trainings");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var trainings = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Array, trainings.ValueKind);
        Assert.Empty(trainings.EnumerateArray());
    }

    [Fact]
    public async Task Get_AfterCreatingTraining_ReturnsOkWithCollectionContainingIt()
    {
        using var factory = new WebApplicationFactory<Program>();
        using var client = factory.CreateClient();

        var created = new { title = "Treinamento C", description = "Descrição C", startDate = "2026-12-20", durationHours = 5 };
        var createResponse = await client.PostAsJsonAsync("/api/trainings", created);
        Assert.Equal(HttpStatusCode.Created, createResponse.StatusCode);

        var listResponse = await client.GetAsync("/api/trainings");
        Assert.Equal(HttpStatusCode.OK, listResponse.StatusCode);

        var trainings = await listResponse.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(JsonValueKind.Array, trainings.ValueKind);
        Assert.Single(trainings.EnumerateArray());

        var item = trainings.EnumerateArray().First();
        Assert.Equal("Treinamento C", item.GetProperty("title").GetString());
    }
}
