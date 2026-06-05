using Microsoft.AspNetCore.Mvc;
using TaskListApi.Application.DTOs;
using TaskListApi.Application.Interfaces;
using TaskListApi.WebApi.Extensions;

namespace TaskListApi.WebApi.Controllers;

[ApiController]
[Route("api/task-lists")]
[Produces("application/json")]
public class TaskListsController(ITaskListService service) : ControllerBase
{
    // ── Guard helper ──────────────────────────────────────────────────────────

    private ActionResult<T> RequireUserId<T>(out string userId)
    {
        var id = HttpContext.GetCurrentUserId();
        if (id is null)
        {
            userId = string.Empty;
            return BadRequest(new { error = "X-User-Id header is required." });
        }
        userId = id;
        return null!; // signal: ok
    }

    // ── GET /api/task-lists ───────────────────────────────────────────────────

    /// <summary>
    /// Get a paginated list of task lists accessible by the requesting user.
    /// Sorted newest first.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<TaskListSummaryDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedResult<TaskListSummaryDto>>> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var guard = RequireUserId<PagedResult<TaskListSummaryDto>>(out var userId);
        if (guard is not null) return guard;

        var result = await service.GetAllForUserAsync(userId, page, pageSize, ct);
        return Ok(result);
    }

    // ── GET /api/task-lists/{id} ──────────────────────────────────────────────

    /// <summary>Get full details of a single task list.</summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(TaskListDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<TaskListDetailDto>> GetById(
        string id, CancellationToken ct = default)
    {
        var guard = RequireUserId<TaskListDetailDto>(out var userId);
        if (guard is not null) return guard;

        var result = await service.GetByIdAsync(id, userId, ct);
        return Ok(result);
    }

    // ── POST /api/task-lists ──────────────────────────────────────────────────

    /// <summary>Create a new task list. The requesting user becomes the owner.</summary>
    [HttpPost]
    [ProducesResponseType(typeof(TaskListDetailDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TaskListDetailDto>> Create(
        [FromBody] CreateTaskListRequest request, CancellationToken ct = default)
    {
        var guard = RequireUserId<TaskListDetailDto>(out var userId);
        if (guard is not null) return guard;

        var result = await service.CreateAsync(request, userId, ct);
        return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    // ── PUT /api/task-lists/{id} ──────────────────────────────────────────────

    /// <summary>Update the title of an existing task list.</summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(TaskListDetailDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<TaskListDetailDto>> Update(
        string id, [FromBody] UpdateTaskListRequest request, CancellationToken ct = default)
    {
        var guard = RequireUserId<TaskListDetailDto>(out var userId);
        if (guard is not null) return guard;

        var result = await service.UpdateAsync(id, request, userId, ct);
        return Ok(result);
    }

    // ── DELETE /api/task-lists/{id} ───────────────────────────────────────────

    /// <summary>Delete a task list. Only the owner can delete.</summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(string id, CancellationToken ct = default)
    {
        var userId = HttpContext.GetCurrentUserId();
        if (userId is null)
            return BadRequest(new { error = "X-User-Id header is required." });

        await service.DeleteAsync(id, userId, ct);
        return NoContent();
    }

    // ── GET /api/task-lists/{id}/shares ───────────────────────────────────────

    /// <summary>Get all users the task list is shared with.</summary>
    [HttpGet("{id}/shares")]
    [ProducesResponseType(typeof(SharedUsersDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SharedUsersDto>> GetShares(
        string id, CancellationToken ct = default)
    {
        var guard = RequireUserId<SharedUsersDto>(out var userId);
        if (guard is not null) return guard;

        var result = await service.GetSharesAsync(id, userId, ct);
        return Ok(result);
    }

    // ── POST /api/task-lists/{id}/shares ──────────────────────────────────────

    /// <summary>Share the task list with another user.</summary>
    [HttpPost("{id}/shares")]
    [ProducesResponseType(typeof(SharedUsersDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status422UnprocessableEntity)]
    public async Task<ActionResult<SharedUsersDto>> AddShare(
        string id, [FromBody] AddShareRequest request, CancellationToken ct = default)
    {
        var guard = RequireUserId<SharedUsersDto>(out var userId);
        if (guard is not null) return guard;

        var result = await service.AddShareAsync(id, request.TargetUserId, userId, ct);
        return Ok(result);
    }

    // ── DELETE /api/task-lists/{id}/shares/{targetUserId} ─────────────────────

    /// <summary>Remove sharing of the task list from a specific user.</summary>
    [HttpDelete("{id}/shares/{targetUserId}")]
    [ProducesResponseType(typeof(SharedUsersDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<SharedUsersDto>> RemoveShare(
        string id, string targetUserId, CancellationToken ct = default)
    {
        var guard = RequireUserId<SharedUsersDto>(out var userId);
        if (guard is not null) return guard;

        var result = await service.RemoveShareAsync(id, targetUserId, userId, ct);
        return Ok(result);
    }
}
