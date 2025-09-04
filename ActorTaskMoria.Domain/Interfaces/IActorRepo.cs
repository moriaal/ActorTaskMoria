using ActorTaskMoria.Domain.Entities;

namespace ActorTaskMoria.Domain.Interfaces;

public interface IActorRepo
{
    Task<IEnumerable<Actor>> GetActorsAsync(
        string? actorName,
        int? minRank,
        int? maxRank,
        string? provider,
        int skip,
        int take);
    Task<Actor?> GetByIdAsync(int id);
    Task AddAsync(Actor actor);
    Task UpdateAsync(Actor actor);
    Task DeleteAsync(int id);
}
