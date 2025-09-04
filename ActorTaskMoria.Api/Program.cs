using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ActorTaskMoria.Api.Handlers;
using ActorTaskMoria.Api.Middlewares;
using ActorTaskMoria.Application.Config;
using ActorTaskMoria.Application.Services;
using ActorTaskMoria.Domain.Interfaces;
using ActorTaskMoria.Infrastructure.Data;
using ActorTaskMoria.Infrastructure.Providers;
using ActorTaskMoria.Infrastructure.Repositories;
using System;

var builder = WebApplication.CreateBuilder(args);

// Load configuration
builder.Configuration
    .AddJsonFile("config/appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile("config/secrets.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Load launchSettings.json applicationUrl
var appUrl = builder.Configuration["profiles:https:applicationUrl"]
             ?? "https://localhost:7184";

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
{
    options.UseInMemoryDatabase("AppDb");
});

// Load config & secrets
builder.Services.Configure<AuthenticationSettings>(
    builder.Configuration.GetSection("Authentication"));
builder.Services.Configure<DatabaseSettings>(
    builder.Configuration.GetSection("Database"));
builder.Services.Configure<PaginationSettings>(
    builder.Configuration.GetSection("Pagination"));

// Bind IMDB scraper provider
builder.Services.Configure<ScraperProviderSettings>(
    builder.Configuration.GetSection("ScraperProviders:IMDB"));

//DI
builder.Services.AddHttpClient<IActorProvider, ImdbActorProvider>();
builder.Services.AddScoped<IActorRepo, ActorRepo>();
builder.Services.AddScoped<ActorService>();

// Load strongly typed settings for immediate use
var authSettings = builder.Configuration
    .GetSection("Authentication")
    .Get<AuthenticationSettings>();

// Fake JWT validation for Swagger testing
builder.Services.AddAuthentication("FakeScheme")
    .AddScheme<Microsoft.AspNetCore.Authentication.AuthenticationSchemeOptions, FakeAuthHandler>("FakeScheme", null);

builder.Services.AddAuthorization();

// Swagger + OAuth2
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Splitit Actors API", Version = "v1" });
    c.AddServer(new OpenApiServer
    {
        Url = appUrl,
        Description = "HTTPS"
    });
    c.AddSecurityDefinition("oauth2", new OpenApiSecurityScheme
    {
        Type = SecuritySchemeType.OAuth2,
        Flows = new OpenApiOAuthFlows
        {
            ClientCredentials = new OpenApiOAuthFlow
            {
                TokenUrl = new Uri(authSettings.TokenUrl),
                Scopes = new Dictionary<string, string>()

            }
        }
    });

    c.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "oauth2"
                }
            },
            new string[]{}
        }
    });
});

builder.Services.AddControllers();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "v1");
        c.OAuthClientId(authSettings.ClientId);
        c.OAuthScopes(authSettings.Scope);
        c.OAuthUsePkce();
    });
}

// global exception middleware
app.UseMiddleware<ExceptionMiddleware>();

// Seed Data
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    var provider = scope.ServiceProvider.GetRequiredService<IActorProvider>();

    if (!db.Actors.Any())
    {
        var actors = await provider.GetTopActorsAsync();
        db.Actors.AddRange(actors);
        await db.SaveChangesAsync();
    }
}
app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
