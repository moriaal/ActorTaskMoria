namespace ActorTaskMoria.Domain.Entities;

public class Actor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Details { get; set; }
    public string? Type { get; set; }
    public int Rank { get; set; }
    public string? Source { get; set; }

    // Extra from scraping
    public string? Bio { get; set; }
    public string? ImageUrl { get; set; }
}
