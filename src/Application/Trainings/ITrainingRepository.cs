namespace TrainingCatalog.Application.Trainings;

public enum TrainingUpdateResult
{
    Updated,
    NotFound,
    DuplicateStartDate
}

// Abstração mínima para permitir substituir o armazenamento em memória por persistência definitiva depois.
public interface ITrainingRepository
{
    // Retorna false quando já existe um treinamento com a mesma startDate.
    bool TryAdd(Training training);

    IReadOnlyCollection<Training> GetAll();

    Training? GetById(Guid id);

    // Atualiza pelo Id de "training"; retorna NotFound/DuplicateStartDate quando não for possível.
    TrainingUpdateResult TryUpdate(Training training);

    // Retorna false quando não existe treinamento com esse Id.
    bool Delete(Guid id);
}
