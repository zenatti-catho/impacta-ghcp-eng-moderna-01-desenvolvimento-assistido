using TrainingCatalog.Application.Trainings;

namespace TrainingCatalog.Infrastructure.Trainings;

// Armazenamento temporário em memória; não sobrevive a reinícios do processo.
public sealed class InMemoryTrainingRepository : ITrainingRepository
{
    private readonly Dictionary<Guid, Training> _trainings = new();
    private readonly Lock _sync = new();

    public bool TryAdd(Training training)
    {
        lock (_sync)
        {
            if (_trainings.Values.Any(existing => existing.StartDate == training.StartDate))
            {
                return false;
            }

            _trainings[training.Id] = training;
            return true;
        }
    }

    public IReadOnlyCollection<Training> GetAll()
    {
        lock (_sync)
        {
            return _trainings.Values.ToList();
        }
    }

    public Training? GetById(Guid id)
    {
        lock (_sync)
        {
            return _trainings.GetValueOrDefault(id);
        }
    }

    public TrainingUpdateResult TryUpdate(Training training)
    {
        lock (_sync)
        {
            if (!_trainings.ContainsKey(training.Id))
            {
                return TrainingUpdateResult.NotFound;
            }

            if (_trainings.Values.Any(existing => existing.Id != training.Id && existing.StartDate == training.StartDate))
            {
                return TrainingUpdateResult.DuplicateStartDate;
            }

            _trainings[training.Id] = training;
            return TrainingUpdateResult.Updated;
        }
    }

    public bool Delete(Guid id)
    {
        lock (_sync)
        {
            return _trainings.Remove(id);
        }
    }
}
