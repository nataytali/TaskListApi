using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TaskListApi.Domain.Entities;

namespace TaskListApi.Infrastructure.Persistence;

public class MongoDbContext
{
    private readonly IMongoDatabase _database;

    public MongoDbContext(IOptions<MongoDbSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        _database = client.GetDatabase(settings.Value.DatabaseName);
        EnsureIndexesAsync(settings.Value.TaskListsCollectionName).GetAwaiter().GetResult();
    }

    public IMongoCollection<TaskList> TaskLists(string collectionName) =>
        _database.GetCollection<TaskList>(collectionName);

    private async Task EnsureIndexesAsync(string collectionName)
    {
        var collection = _database.GetCollection<TaskList>(collectionName);

        // Index for owner queries + sort by createdAt desc
        var ownerIndex = new CreateIndexModel<TaskList>(
            Builders<TaskList>.IndexKeys
                .Ascending(x => x.OwnerId)
                .Descending(x => x.CreatedAt),
            new CreateIndexOptions { Name = "idx_owner_created" });

        // Index for sharedWith queries
        var sharedIndex = new CreateIndexModel<TaskList>(
            Builders<TaskList>.IndexKeys.Ascending(x => x.SharedWith),
            new CreateIndexOptions { Name = "idx_shared_with" });

        await collection.Indexes.CreateManyAsync([ownerIndex, sharedIndex]);
    }
}
