using ActorTaskMoria.Api.DTOs;

namespace ActorTaskMoria.Api.Models;

public class ActorsResponse
{
    public List<ActorListDto> Actors { get; set; } = new();
}
