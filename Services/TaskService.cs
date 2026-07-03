using Microsoft.EntityFrameworkCore;
using TaskApi.Data;
using TaskApi.Models;

namespace TaskApi.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;

    public TaskService(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync() =>
        await _db.Tasks.ToListAsync();

    public async Task<TaskItem?> GetByIdAsync(int id) =>
        await _db.Tasks.FindAsync(id);

    public async Task<TaskItem> CreateAsync(TaskItem item)
    {
        item.CreatedAt = DateTime.UtcNow;
        _db.Tasks.Add(item);
        await _db.SaveChangesAsync();
        return item;
    }

    public async Task<bool> UpdateAsync(int id, TaskItem item)
    {
        var existing = await _db.Tasks.FindAsync(id);
        if (existing is null) return false;

        existing.Title = item.Title;
        existing.IsCompleted = item.IsCompleted;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _db.Tasks.FindAsync(id);
        if (existing is null) return false;

        _db.Tasks.Remove(existing);
        await _db.SaveChangesAsync();
        return true;
    }
}