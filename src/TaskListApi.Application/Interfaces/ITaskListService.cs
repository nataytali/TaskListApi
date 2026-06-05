using TaskListApi.Application.DTOs;

namespace TaskListApi.Application.Interfaces;

public interface ITaskListService
{
    Task<TaskListDetailDto> GetByIdAsync(
        string id, string requestingUserId, CancellationToken ct = default);

    Task<PagedResult<TaskListSummaryDto>> GetAllForUserAsync(
        string userId, int page, int pageSize, CancellationToken ct = default);

    Task<TaskListDetailDto> CreateAsync(
        CreateTaskListRequest request, string ownerId, CancellationToken ct = default);

    Task<TaskListDetailDto> UpdateAsync(
        string id, UpdateTaskListRequest request, string requestingUserId, CancellationToken ct = default);

    Task DeleteAsync(
        string id, string requestingUserId, CancellationToken ct = default);

    Task<SharedUsersDto> AddShareAsync(
        string id, string targetUserId, string requestingUserId, CancellationToken ct = default);

    Task<SharedUsersDto> GetSharesAsync(
        string id, string requestingUserId, CancellationToken ct = default);

    Task<SharedUsersDto> RemoveShareAsync(
        string id, string targetUserId, string requestingUserId, CancellationToken ct = default);
}
