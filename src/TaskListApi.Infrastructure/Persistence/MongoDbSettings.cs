namespace TaskListApi.Infrastructure.Persistence;

public class MongoDbSettings
{
    public string ConnectionString { get; set; } = "mongodb://localhost:27017";
    public string DatabaseName { get; set; } = "TaskListDb";
    public string TaskListsCollectionName { get; set; } = "task_lists";
}
