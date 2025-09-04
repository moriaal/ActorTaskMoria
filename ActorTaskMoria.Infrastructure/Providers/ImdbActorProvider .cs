using System.Net.Http;
using System.Text.Json;
using HtmlAgilityPack;
using Microsoft.Extensions.Options;
using ActorTaskMoria.Application.Config;
using ActorTaskMoria.Domain.Entities;
using ActorTaskMoria.Domain.Interfaces;
using static System.Net.WebRequestMethods;


namespace ActorTaskMoria.Infrastructure.Providers;

public class ImdbActorProvider : IActorProvider
{
    private readonly HttpClient _http;
    public string ProviderName => _settings.ProviderName;
    private readonly ScraperProviderSettings _settings;

    public ImdbActorProvider(IOptionsMonitor<ScraperProviderSettings> options, HttpClient http)
    {
        _settings = options.CurrentValue ?? throw new ArgumentNullException(nameof(options));
        _http = http;
    }

    public async Task<IEnumerable<Actor>> GetTopActorsAsync()
    {
        if (string.IsNullOrEmpty(_settings.ActorsListUrl))
            throw new InvalidOperationException("IMDB URL not configured");

        var url = _settings.ActorsListUrl;
        var html = await _http.GetStringAsync(url);
        var doc = new HtmlDocument();
        doc.LoadHtml(html);

        // Find the JSON-LD <script> tag
        var scriptNode = doc.DocumentNode
            .SelectSingleNode(_settings.ScriptNodeXPath);

        if (scriptNode == null)
            return new List<Actor>();

        var json = scriptNode.InnerText;

        using var docJson = JsonDocument.Parse(json);
        var items = docJson.RootElement.GetProperty("itemListElement");

        var actors = new List<Actor>();
        int rank = 1;

        foreach (var item in items.EnumerateArray())
        {
            var person = item.GetProperty("item");
            var name = person.GetProperty("name").GetString();
            var urlPerson = person.GetProperty("url").GetString();

            actors.Add(new Actor
            {
                Name = name ?? string.Empty,
                Rank = rank++,
                Source = _settings.ProviderName,
                Details = urlPerson ?? string.Empty
            });
        }

        return actors;
    }
}
