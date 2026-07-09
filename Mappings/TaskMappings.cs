
using TaskApi.Dtos;
using TaskApi.Models;

namespace TaskApi.Mappings;

public static class TaskMappings
{
    public static TaskResponse ToResponse(TaskItem item) => new (item.Id, item.Title, item.IsCompleted, item.CreatedAt);
}