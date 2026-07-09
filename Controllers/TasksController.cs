using Microsoft.AspNetCore.Mvc;
using TaskApi.Dtos;
using TaskApi.Mappings;
using TaskApi.Models;
using TaskApi.Services;

namespace TaskApi.Controllers;

[ApiController]
[Route("[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IEnumerable<TaskResponse>> GetAll() => (await _taskService.GetAllAsync()).Select(TaskMappings.ToResponse);

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskResponse>> GetById(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        return task is null ? NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Task not found",
            Detail = $"No task found with ID {id}."
        }

        ) : TaskMappings.ToResponse(task);
    }

    [HttpPost]
    public async Task<ActionResult<TaskResponse>> Create(CreateTaskDto dto)
    {
        var taskItem = new TaskItem
        {
            Title = dto.Title,
            IsCompleted = dto.IsCompleted,
        };

        var created = await _taskService.CreateAsync(taskItem);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, TaskMappings.ToResponse(created));
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, UpdateTaskDto dto)
    {
        var taskItem = new TaskItem
        {
            Title = dto.Title,
            IsCompleted = dto.IsCompleted
        };

        return await _taskService.UpdateAsync(id, taskItem) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await _taskService.DeleteAsync(id) ? NoContent() : NotFound();
    }
}