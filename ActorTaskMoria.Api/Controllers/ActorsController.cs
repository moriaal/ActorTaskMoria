using Microsoft.AspNetCore.Mvc;
using ActorTaskMoria.Api.DTOs;
using ActorTaskMoria.Api.Models;
using ActorTaskMoria.Application.Services;
using ActorTaskMoria.Domain.Entities;

namespace ActorTaskMoria.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
//[Authorize] Can't use because the token returned is not real JWT
public class ActorsController : ControllerBase
{
    private readonly ActorService _service;

    public ActorsController(ActorService service)
    {
        _service = service;
    }

    [HttpGet] // GET /api/v1/actors?actorName=&minRank=&maxRank=&provider=&skip=0&take=20
    [ProducesResponseType(typeof(ApiResponse<List<object>>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    [ProducesResponseType(typeof(ApiResponse<object>), 401)]
    [ProducesResponseType(typeof(ApiResponse<object>), 403)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    [ProducesResponseType(typeof(ApiResponse<object>), 500)]
    public async Task<IActionResult> GetActors(
        [FromQuery] string? actorName,
        [FromQuery] int? minRank,
        [FromQuery] int? maxRank,
        [FromQuery] string? provider,
        [FromQuery] int skip = 0,
        [FromQuery] int take = 20
        )
    {
        var actors = await _service.GetActorsAsync(actorName, minRank, maxRank, provider, skip, take);
        var result = actors.Select(a => new
        {
            a.Id, a.Name 
        });
        
        return Ok(new ApiResponse<IEnumerable<object>>
        {
            StatusCode = 200,
            IsSuccess = true,
            Actor = result
        });
    }

    [HttpGet("{id:int}")] // GET /api/v1/actors/{id}
    [ProducesResponseType(typeof(ApiResponse<Actor>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> GetById([FromRoute] int id)
    {
        var actor = await _service.GetByIdAsync(id);
        if (actor is null) 
            return NotFound(new ApiResponse<object>
        {
            IsSuccess = false,
            StatusCode = 404,
            Errors = new() { new ApiError { Code = "NotFound", Message = "Actor not found" } }
        });
        return Ok(new ApiResponse<Actor>
        {
            StatusCode = 200,
            IsSuccess = true,
            Actor = actor
        });
    }

    [HttpPost] // POST /api/v1/actors
    [ProducesResponseType(typeof(ApiResponse<Actor>), 201)]
    [ProducesResponseType(typeof(ApiResponse<object>), 400)]
    public async Task<IActionResult> Create([FromBody] CreateUpdateActorRequest actorRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse<Actor>
            {
                IsSuccess = false,
                StatusCode = 400,
                Errors = ModelState.SelectMany(v => v.Value!.Errors
                       .Select(e => new ApiError { Code = "Validation", Message = $"{v.Key}: {e.ErrorMessage}" }))
                       .ToList()
            });

        var actor = new Actor
        {
            Name = actorRequest.Name,
            Details = actorRequest.Details,
            Type = actorRequest.Type,
            Rank = actorRequest.Rank,
            Source = actorRequest.Source
        };
        await _service.AddActorAsync(actor);

        return CreatedAtAction(nameof(GetById), new { id = actor.Id }, new ApiResponse<Actor>
        {
            IsSuccess = true,
            StatusCode = 201,
            Actor = actor
        });

    }

    [HttpPut("{id:int}")]  // PUT /api/v1/actors/{id}
    [ProducesResponseType(typeof(ApiResponse<Actor>), 200)]
    [ProducesResponseType(typeof(ApiResponse<object>), 404)]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] CreateUpdateActorRequest actorRequest)
    {
        if (!ModelState.IsValid)
            return BadRequest(new ApiResponse<object>
            {
                IsSuccess = false,
                StatusCode = 404,
                Errors = ModelState.SelectMany(v => v.Value!.Errors
                    .Select(e => new ApiError { Code = "Validation", Message = $"{v.Key}: {e.ErrorMessage}" }))
                    .ToList()
            });

        var existing = await _service.GetByIdAsync(id);
        if (existing is null)
            return NotFound(new ApiResponse<Actor>
            {
                IsSuccess = false,
                StatusCode = 404,
                Errors = new() { new ApiError { Code = "NotFound", Message = "Actor not found" } }
            });

        existing.Name = actorRequest.Name;
        existing.Details = actorRequest.Details;
        existing.Type = actorRequest.Type;
        existing.Rank = actorRequest.Rank;
        existing.Source = actorRequest.Source;

        await _service.UpdateActorAsync(existing);
        return StatusCode(200, new ApiResponse<Actor> { IsSuccess = true, StatusCode = 200 });
    }

    [HttpDelete("{id}")] // DELETE /api/v1/actors/{id}
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete([FromRoute] int id)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing == null)
            return NotFound(new ApiResponse<object>
            {
                IsSuccess = false,
                StatusCode = 404,
                Errors = new() { new ApiError { Code = "NotFound", Message = "Actor not found" } }
            });

        await _service.DeleteActorAsync(id);

        return NoContent();
    }
}
