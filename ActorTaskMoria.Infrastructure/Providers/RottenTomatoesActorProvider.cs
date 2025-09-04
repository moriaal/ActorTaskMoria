using ActorTaskMoria.Domain.Entities;
using ActorTaskMoria.Domain.Interfaces;

namespace SplititActorTask.Infrastructure.Providers;

public class RottenTomatoesActorProvider : IActorProvider
{
    public string ProviderName => "RottenTomatoes";

    // Stub provider (to show multi provider support)
    public Task<IEnumerable<Actor>> GetTopActorsAsync()
        => Task.FromResult<IEnumerable<Actor>>(Array.Empty<Actor>());
}
