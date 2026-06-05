using TaskListApi.Application.Interfaces;
using TaskListApi.Application.Services;
using TaskListApi.Domain.Interfaces;
using TaskListApi.Infrastructure.Persistence;
using TaskListApi.Infrastructure.Repositories;

namespace TaskListApi.WebApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services) =>
        services.AddScoped<ITaskListService, TaskListService>();

    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<MongoDbSettings>(
            configuration.GetSection(nameof(MongoDbSettings)));

        services.AddSingleton<MongoDbContext>();
        services.AddScoped<ITaskListRepository, MongoTaskListRepository>();

        return services;
    }
}
