using TaskApi.Models;

namespace TaskApi.Services;

public interface ITaskService
{
    Task<IEnumerable<TaskItem>> GetAllAsync();
    Task<TaskItem?> GetByIdAsync(int id);
    Task<TaskItem> CreateAsync(TaskItem item);
    Task<bool> UpdateAsync(int id, TaskItem item);
    Task<bool> DeleteAsync(int id);
}