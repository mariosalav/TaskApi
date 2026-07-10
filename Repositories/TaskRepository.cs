using Microsoft.EntityFrameworkCore;
using TaskApi.Data;
using TaskApi.Models;

namespace TaskApi.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _db;

    public TaskRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync() => await _db.Tasks.ToListAsync();
    public async Task<TaskItem?> GetByIdAsync(int id) => await _db.Tasks.FindAsync(id);
    public async Task AddAsync(TaskItem task) => await _db.Tasks.AddAsync(task);
    public async Task SaveChangesAsync() => await _db.SaveChangesAsync();
    public async Task<IEnumerable<TaskItem>> GetCompletedAsync() => await _db.Tasks.Where(t => t.IsCompleted).ToListAsync();
    public void Remove(TaskItem item) => _db.Tasks.Remove(item);
}