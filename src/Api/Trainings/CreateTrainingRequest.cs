namespace TrainingCatalog.Api.Trainings;

public sealed record CreateTrainingRequest(string? Title, string? Description, string? StartDate, int? DurationHours);
