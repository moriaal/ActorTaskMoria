using ActorTaskMoria.Domain.Entities;

namespace ActorTaskMoria.Domain.Interfaces;

public interface IActorProvider
{
    string ProviderName { get; }
    Task<IEnumerable<Actor>> GetTopActorsAsync();
}
