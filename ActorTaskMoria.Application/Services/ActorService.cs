using ActorTaskMoria.Domain.Entities;
using ActorTaskMoria.Domain.Interfaces;

namespace ActorTaskMoria.Application.Services;

public class ActorService
{
    private readonly IActorRepo _repo;

    public ActorService(IActorRepo repo)
    {
        _repo = repo;
    }

    public Task<IEnumerable<Actor>> GetActorsAsync(
        string? actorName,
        int? minRank,
        int? maxRank,
        string? provider,
        int skip,
        int take) =>

        _repo.GetActorsAsync(actorName, minRank, maxRank, provider, skip, take);

    public Task<Actor?> GetByIdAsync(int id) => _repo.GetByIdAsync(id);

    public Task AddActorAsync(Actor actor) => _repo.AddAsync(actor);

    public Task UpdateActorAsync(Actor actor) => _repo.UpdateAsync(actor);

    public Task DeleteActorAsync(int id) => _repo.DeleteAsync(id);
}
