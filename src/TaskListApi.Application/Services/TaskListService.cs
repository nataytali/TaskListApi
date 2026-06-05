using TaskListApi.Application.DTOs;
using TaskListApi.Application.Exceptions;
using TaskListApi.Application.Interfaces;
using TaskListApi.Domain.Entities;
using TaskListApi.Domain.Interfaces;

namespace TaskListApi.Application.Services;

public class TaskListService(ITaskListRepository repository) : ITaskListService
{
    // ── Helpers ───────────────────────────────────────────────────────────────

    private static bool HasAccess(TaskList list, string userId) =>
        list.OwnerId == userId || list.SharedWith.Contains(userId);

    private static TaskListDetailDto ToDetailDto(TaskList list) => new(
        list.Id,
        list.Title,
        list.OwnerId,
        list.SharedWith,
        list.CreatedAt,
        list.UpdatedAt);

    private static TaskListSummaryDto ToSummaryDto(TaskList list) => new(
        list.Id,
        list.Title,
        list.CreatedAt);

    private static void ValidateTitle(string title)
    {
        if (string.IsNullOrWhiteSpace(title) || title.Length > 255)
            throw new ValidationException("Title must be between 1 and 255 characters.");
    }

    private async Task<TaskList> GetAccessibleOrThrowAsync(
        string id, string userId, CancellationToken ct)
    {
        var list = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Task list '{id}' not found.");

        if (!HasAccess(list, userId))
            throw new ForbiddenException("You do not have access to this task list.");

        return list;
    }

    // ── Operations ────────────────────────────────────────────────────────────

    public async Task<TaskListDetailDto> GetByIdAsync(
        string id, string requestingUserId, CancellationToken ct = default)
    {
        var list = await GetAccessibleOrThrowAsync(id, requestingUserId, ct);
        return ToDetailDto(list);
    }

    public async Task<PagedResult<TaskListSummaryDto>> GetAllForUserAsync(
        string userId, int page, int pageSize, CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 10;
        if (pageSize > 100) pageSize = 100;

        var (items, total) = await repository.GetAllForUserAsync(userId, page, pageSize, ct);

        return new PagedResult<TaskListSummaryDto>(
            items.Select(ToSummaryDto),
            page,
            pageSize,
            total);
    }

    public async Task<TaskListDetailDto> CreateAsync(
        CreateTaskListRequest request, string ownerId, CancellationToken ct = default)
    {
        ValidateTitle(request.Title);

        var list = new TaskList
        {
            Title = request.Title.Trim(),
            OwnerId = ownerId
        };

        var created = await repository.CreateAsync(list, ct);
        return ToDetailDto(created);
    }

    public async Task<TaskListDetailDto> UpdateAsync(
        string id, UpdateTaskListRequest request, string requestingUserId, CancellationToken ct = default)
    {
        ValidateTitle(request.Title);

        var list = await GetAccessibleOrThrowAsync(id, requestingUserId, ct);

        list.Title = request.Title.Trim();
        list.UpdatedAt = DateTime.UtcNow;

        var updated = await repository.UpdateAsync(list, ct);
        return ToDetailDto(updated);
    }

    public async Task DeleteAsync(
        string id, string requestingUserId, CancellationToken ct = default)
    {
        var list = await repository.GetByIdAsync(id, ct)
            ?? throw new NotFoundException($"Task list '{id}' not found.");

        if (list.OwnerId != requestingUserId)
            throw new ForbiddenException("Only the owner can delete a task list.");

        await repository.DeleteAsync(id, ct);
    }

    public async Task<SharedUsersDto> AddShareAsync(
        string id, string targetUserId, string requestingUserId, CancellationToken ct = default)
    {
        var list = await GetAccessibleOrThrowAsync(id, requestingUserId, ct);

        if (list.OwnerId == targetUserId)
            throw new ValidationException("Cannot share a list with its owner.");

        if (!list.SharedWith.Contains(targetUserId))
        {
            list.SharedWith.Add(targetUserId);
            list.UpdatedAt = DateTime.UtcNow;
            await repository.UpdateAsync(list, ct);
        }

        return new SharedUsersDto(list.Id, list.SharedWith);
    }

    public async Task<SharedUsersDto> GetSharesAsync(
        string id, string requestingUserId, CancellationToken ct = default)
    {
        var list = await GetAccessibleOrThrowAsync(id, requestingUserId, ct);
        return new SharedUsersDto(list.Id, list.SharedWith);
    }

    public async Task<SharedUsersDto> RemoveShareAsync(
        string id, string targetUserId, string requestingUserId, CancellationToken ct = default)
    {
        var list = await GetAccessibleOrThrowAsync(id, requestingUserId, ct);

        list.SharedWith.Remove(targetUserId);
        list.UpdatedAt = DateTime.UtcNow;
        await repository.UpdateAsync(list, ct);

        return new SharedUsersDto(list.Id, list.SharedWith);
    }
}
