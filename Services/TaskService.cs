using TaskApi.Models;
using TaskApi.Repositories;

namespace TaskApi.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _repository;

    public TaskService(ITaskRepository repository)
    {
        this._repository = repository;
    }

    public  Task<IEnumerable<TaskItem>> GetAllAsync() =>
         _repository.GetAllAsync();

    public  Task<TaskItem?> GetByIdAsync(int id) =>
         _repository.GetByIdAsync(id);

    public async Task<TaskItem> CreateAsync(TaskItem item)
    {
        item.CreatedAt = DateTime.UtcNow;
        await _repository.AddAsync(item);
        await _repository.SaveChangesAsync();
        return item;
    }

    public async Task<bool> UpdateAsync(int id, TaskItem item)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;

        existing.Title = item.Title;
        existing.IsCompleted = item.IsCompleted;
        await _repository.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing is null) return false;

        _repository.Remove(existing);
        await _repository.SaveChangesAsync();
        return true;
    }
}