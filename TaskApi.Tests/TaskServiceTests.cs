using Moq;
using TaskApi.Models;
using TaskApi.Repositories;
using TaskApi.Services;
using Xunit;

namespace TaskApi.Tests;

public class TaskServiceTests
{
    [Fact]
    public async Task UpdateAsync_ReturnsFalse_WhenTaskDoesNotExist()
    {
        // Arrange
        var mockRepo = new Mock<ITaskRepository>();
        mockRepo
        .Setup(repo => repo.GetByIdAsync(99))
        .ReturnsAsync((TaskItem?)null);

        var service = new TaskService(mockRepo.Object);

        // Act
        var result = await service.UpdateAsync(99, new TaskItem { Title = "Non-existent Task", IsCompleted = false });

        // Assert
        Assert.False(result);
    }

    [Fact]
    public async Task UpdateAsync_ReturnsTrue_WhenTaskExists()
    {
        // Arrange
        var mockRepo = new Mock<ITaskRepository>();
        var existingTask = new TaskItem {Id = 1, Title = "Existing Task", IsCompleted = false};
        mockRepo
        .Setup(repo => repo.GetByIdAsync(existingTask.Id))
        .ReturnsAsync(existingTask);

        var service = new TaskService(mockRepo.Object);

        // Act
        var result = await service.UpdateAsync(existingTask.Id, new TaskItem { Title = "Updated Task", IsCompleted = true });

        // Assert
        Assert.True(result);
    }

    [Fact]
    public async Task UpdateAsync_DoesNotSave_WhenTaskDoesNotExist()
    {
        // Arrange
        var mockRepo = new Mock<ITaskRepository>();
        mockRepo
            .Setup(repo => repo.GetByIdAsync(99))
            .ReturnsAsync((TaskItem?)null);

        var service = new TaskService(mockRepo.Object);

        // Act
        await service.UpdateAsync(99, new TaskItem { Title = "X" });

        // Assert — the service must NOT have tried to save
        mockRepo.Verify(repo => repo.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_SavesOnce_WhenTaskExists()
    {
        // Arrange
        var mockRepo = new Mock<ITaskRepository>();
        var existingTask = new TaskItem {Id = 1, Title = "Existing Task", IsCompleted = false};
        mockRepo
            .Setup(repo => repo.GetByIdAsync(existingTask.Id))
            .ReturnsAsync(existingTask);
        var service = new TaskService(mockRepo.Object);

        // Act
        await service.UpdateAsync(existingTask.Id, new TaskItem { Title = "Updated Task", IsCompleted = true });

        // Assert
        mockRepo.Verify(repo => repo.SaveChangesAsync(), Times.Once);
    }
}