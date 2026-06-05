using TaskListApi.Domain.Entities;

namespace TaskListApi.Domain.Interfaces;

public interface ITaskListRepository
{
    Task<TaskList?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<(IEnumerable<TaskList> Items, long TotalCount)> GetAllForUserAsync(
        string userId, int page, int pageSize, CancellationToken ct = default);
    Task<TaskList> CreateAsync(TaskList taskList, CancellationToken ct = default);
    Task<TaskList> UpdateAsync(TaskList taskList, CancellationToken ct = default);
    Task DeleteAsync(string id, CancellationToken ct = default);
}
