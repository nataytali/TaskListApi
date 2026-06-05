using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TaskListApi.Domain.Entities;
using TaskListApi.Domain.Interfaces;
using TaskListApi.Infrastructure.Persistence;
using TaskListApi.Application.Exceptions;

namespace TaskListApi.Infrastructure.Repositories;

public class MongoTaskListRepository(
    MongoDbContext context,
    IOptions<MongoDbSettings> settings) : ITaskListRepository
{
    private readonly IMongoCollection<TaskList> _collection =
        context.TaskLists(settings.Value.TaskListsCollectionName);

    public async Task<TaskList?> GetByIdAsync(string id, CancellationToken ct = default) =>
        await _collection
            .Find(x => x.Id == id)
            .FirstOrDefaultAsync(ct);

    public async Task<(IEnumerable<TaskList> Items, long TotalCount)> GetAllForUserAsync(
        string userId, int page, int pageSize, CancellationToken ct = default)
    {
        // User is owner OR listed in sharedWith
        var filter = Builders<TaskList>.Filter.Or(
            Builders<TaskList>.Filter.Eq(x => x.OwnerId, userId),
            Builders<TaskList>.Filter.AnyEq(x => x.SharedWith, userId));

        var sortDef = Builders<TaskList>.Sort.Descending(x => x.CreatedAt);

        var totalCount = await _collection.CountDocumentsAsync(filter, cancellationToken: ct);

        var items = await _collection
            .Find(filter)
            .Sort(sortDef)
            .Skip((page - 1) * pageSize)
            .Limit(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<TaskList> CreateAsync(TaskList taskList, CancellationToken ct = default)
    {
        await _collection.InsertOneAsync(taskList, cancellationToken: ct);
        return taskList;
    }

    public async Task<TaskList> UpdateAsync(TaskList taskList, CancellationToken ct = default)
    {
        var result = await _collection.ReplaceOneAsync(
            x => x.Id == taskList.Id,
            taskList,
            cancellationToken: ct);

        if (result.MatchedCount == 0)
            throw new NotFoundException($"Task list '{taskList.Id}' not found during update.");

        return taskList;
    }

    public async Task DeleteAsync(string id, CancellationToken ct = default) =>
        await _collection.DeleteOneAsync(x => x.Id == id, ct);
}
