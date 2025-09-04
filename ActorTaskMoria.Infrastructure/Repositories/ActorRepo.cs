using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using ActorTaskMoria.Application.Config;
using ActorTaskMoria.Domain.Entities;
using ActorTaskMoria.Domain.Interfaces;
using ActorTaskMoria.Infrastructure.Data;

namespace ActorTaskMoria.Infrastructure.Repositories;

public class ActorRepo : IActorRepo
{
    private readonly AppDbContext _context;
    private readonly PaginationSettings _pagination;

    public ActorRepo(AppDbContext context, IOptions<PaginationSettings> pagination)
    {
        _context = context;
        _pagination = pagination.Value;
    }

    public async Task<IEnumerable<Actor>> GetActorsAsync(
        string? actorName,
        int? minRank,
        int? maxRank,
        string? provider,
        int skip,
        int take)
    {
        var query = _context.Actors.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(actorName))
            query = query.Where(a => EF.Functions.Like(a.Name, $"%{actorName}%"));

        if (minRank.HasValue)
            query = query.Where(a => a.Rank >= minRank.Value);

        if (maxRank.HasValue)
            query = query.Where(a => a.Rank <= maxRank.Value);

        if (!string.IsNullOrWhiteSpace(provider))
            query = query.Where(a => a.Source != null && a.Source.Equals(provider, StringComparison.OrdinalIgnoreCase));

        // Enforce pagination defaults/limits from PaginationSettings
        var effectiveTake = take > 0 ? Math.Min(take, _pagination.MaxPageSize) : _pagination.DefaultPageSize;
        var effectiveSkip = Math.Max(0, skip);

        return await query
            .OrderBy(a => a.Rank)
            .Skip(effectiveSkip)
            .Take(effectiveTake)
            .ToListAsync();
    }

    public async Task<Actor?> GetByIdAsync(int id) =>
        await _context.Actors.FirstOrDefaultAsync(a => a.Id == id);

    public async Task AddAsync(Actor actor)
    {
        if (await _context.Actors.AnyAsync(a => a.Rank == actor.Rank))
            throw new InvalidOperationException("Duplicate rank not allowed.");

        await _context.Actors.AddAsync(actor);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Actor actor)
    {
        if (await _context.Actors.AnyAsync(a => a.Rank == actor.Rank && a.Id != actor.Id))
            throw new InvalidOperationException("Duplicate rank not allowed.");

        _context.Actors.Update(actor);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var actor = _context.Actors.SingleOrDefault(a => a.Id == id);
        if (actor == null)
            throw new KeyNotFoundException("Actor not found.");

        _context.Actors.Remove(actor);
        await _context.SaveChangesAsync();
    }
}