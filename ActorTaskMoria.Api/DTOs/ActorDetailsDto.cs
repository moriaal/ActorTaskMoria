namespace ActorTaskMoria.Api.DTOs;

public class ActorDetailsDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int Rank { get; set; }
    public string Source { get; set; } = string.Empty;
}
