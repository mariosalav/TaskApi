using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using TaskApi.Data;
using TaskApi.Models;
using TaskApi.Repositories;
using Xunit;

namespace TaskApi.Tests;

public class TaskRepositoryTests: IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly AppDbContext _db;

    public TaskRepositoryTests()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        _db = new AppDbContext(options);
        _db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        _db.Dispose();
        _connection.Close();
    }

    [Fact]
    public async Task AddAsync_GetByIdAsync_PersistAndReturnsTask()
    {
        // Arrange
        var repo = new TaskRepository(_db);
        var task = new TaskItem { Title = "Integration Test Task", IsCompleted = false };

        // Act
        await repo.AddAsync(task);
        await repo.SaveChangesAsync();
        var loaded = await repo.GetByIdAsync(task.Id);

        // Assert
        Assert.NotNull(loaded);
        Assert.Equal(task.Id, loaded.Id);
        Assert.True(loaded.Id > 0);
    }

    [Fact]
    public async Task GetCompletedAsync_ReturnsOnlyCompletedTasks()
    {
        // Arrange
        var repo = new TaskRepository(_db);
        var task1 = new TaskItem { Title = "Task 1", IsCompleted = true };
        var task2 = new TaskItem { Title = "Task 2", IsCompleted = false };
        var task3 = new TaskItem { Title = "Task 3", IsCompleted = true };

        // Act
        await repo.AddAsync(task1);
        await repo.AddAsync(task2);
        await repo.AddAsync(task3);
        await repo.SaveChangesAsync();
        
        var completedTasks = await repo.GetCompletedAsync();

        // Assert
        Assert.Equal(2, completedTasks.Count());
        Assert.Contains(task1, completedTasks);
        Assert.Contains(task3, completedTasks);
        Assert.DoesNotContain(task2, completedTasks);
    }

}