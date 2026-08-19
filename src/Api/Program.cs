using TrainingCatalog.Api.Trainings;
using TrainingCatalog.Application.Trainings;
using TrainingCatalog.Infrastructure.Trainings;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton<ITrainingRepository, InMemoryTrainingRepository>();
builder.Services.AddOpenApi();

var app = builder.Build();

app.UseHttpsRedirection();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options => options.SwaggerEndpoint("/openapi/v1.json", "TrainingCatalog API v1"));
}

app.MapTrainingEndpoints();

app.Run();

// Necessário para expor Program a projetos de teste (WebApplicationFactory).
public partial class Program { }
