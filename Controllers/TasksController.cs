using Microsoft.AspNetCore.Mvc;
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
    public async Task<IEnumerable<TaskItem>> GetAll() => await _taskService.GetAllAsync();

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskItem>> GetById(int id)
    {
        var task = await _taskService.GetByIdAsync(id);
        return task is null ? NotFound(new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = "Task not found",
            Detail = $"No task found with ID {id}."
        }

        ) : task;
    }

    [HttpPost]
    public async Task<ActionResult<TaskItem>> Create(TaskItem item)
    {
        var created = await _taskService.CreateAsync(item);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, TaskItem item)
    {
        return await _taskService.UpdateAsync(id, item) ? NoContent() : NotFound();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        return await _taskService.DeleteAsync(id) ? NoContent() : NotFound();
    }
}