using System.Globalization;
using TrainingCatalog.Application.Trainings;

namespace TrainingCatalog.Api.Trainings;

public static class TrainingEndpoints
{
    public static void MapTrainingEndpoints(this WebApplication app)
    {
        app.MapGet("/api/trainings", (ITrainingRepository repository) => Results.Ok(repository.GetAll()));

        app.MapGet("/api/trainings/{id:guid}", (Guid id, ITrainingRepository repository) =>
            repository.GetById(id) is { } training ? Results.Ok(training) : Results.NotFound());

        app.MapPut("/api/trainings/{id:guid}", (Guid id, CreateTrainingRequest request, ITrainingRepository repository) =>
        {
            if (!TryValidate(request, out var errors, out var startDate))
            {
                return Results.Json(new { errors }, statusCode: StatusCodes.Status400BadRequest);
            }

            var training = new Training(id, request.Title!, request.Description!, startDate, request.DurationHours!.Value);

            return repository.TryUpdate(training) switch
            {
                TrainingUpdateResult.NotFound => Results.NotFound(),
                TrainingUpdateResult.DuplicateStartDate => Results.Json(
                    new { errors = new Dictionary<string, string[]> { ["startDate"] = new[] { "Já existe um treinamento cadastrado com esta data de início." } } },
                    statusCode: StatusCodes.Status409Conflict),
                _ => Results.Ok(training)
            };
        });

        app.MapDelete("/api/trainings/{id:guid}", (Guid id, ITrainingRepository repository) =>
            repository.Delete(id) ? Results.NoContent() : Results.NotFound());

        app.MapPost("/api/trainings", (CreateTrainingRequest request, ITrainingRepository repository) =>
        {
            if (!TryValidate(request, out var errors, out var startDate))
            {
                return Results.Json(new { errors }, statusCode: StatusCodes.Status400BadRequest);
            }

            var training = new Training(
                Guid.NewGuid(),
                request.Title!,
                request.Description!,
                startDate,
                request.DurationHours!.Value);

            if (!repository.TryAdd(training))
            {
                var conflictErrors = new Dictionary<string, string[]>
                {
                    ["startDate"] = new[] { "Já existe um treinamento cadastrado com esta data de início." }
                };

                return Results.Json(new { errors = conflictErrors }, statusCode: StatusCodes.Status409Conflict);
            }

            return Results.Created($"/api/trainings/{training.Id}", training);
        });
    }

    private static bool TryValidate(CreateTrainingRequest request, out Dictionary<string, string[]> errors, out DateOnly startDate)
    {
        errors = new Dictionary<string, string[]>();
        startDate = default;

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            errors["title"] = new[] { "O título é obrigatório." };
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            errors["description"] = new[] { "A descrição é obrigatória." };
        }

        if (string.IsNullOrWhiteSpace(request.StartDate))
        {
            errors["startDate"] = new[] { "A data de início é obrigatória." };
        }
        else if (!DateOnly.TryParseExact(request.StartDate, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out startDate))
        {
            errors["startDate"] = new[] { "A data de início deve estar no formato AAAA-MM-DD." };
        }

        if (request.DurationHours is null || request.DurationHours <= 0)
        {
            errors["durationHours"] = new[] { "A carga horária deve ser maior que zero." };
        }

        return errors.Count == 0;
    }
}
