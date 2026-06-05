namespace TaskListApi.Application.DTOs;

// ── Request DTOs ──────────────────────────────────────────────────────────────

public record CreateTaskListRequest(string Title);

public record UpdateTaskListRequest(string Title);

public record AddShareRequest(string TargetUserId);

// ── Response DTOs ─────────────────────────────────────────────────────────────

public record TaskListSummaryDto(string Id, string Title, DateTime CreatedAt);

public record TaskListDetailDto(
    string Id,
    string Title,
    string OwnerId,
    List<string> SharedWith,
    DateTime CreatedAt,
    DateTime UpdatedAt);

public record PagedResult<T>(
    IEnumerable<T> Items,
    int Page,
    int PageSize,
    long TotalCount)
{
    public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public record SharedUsersDto(string TaskListId, List<string> UserIds);
