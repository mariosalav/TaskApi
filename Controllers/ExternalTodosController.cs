using Microsoft.AspNetCore.Mvc;
using TaskApi.ExternalDtos;
using TaskApi.Clients;


namespace TaskApi.Controllers;

[ApiController]
[Route("[controller]")]
public class ExternalTodosController : ControllerBase
{
    private readonly IExternalTodoClient _client;

    public ExternalTodosController(IExternalTodoClient client)
    {
        _client = client;
    }

    [HttpGet]
    public async Task<ActionResult<List<ExternalTodo>>> GetAll()
    {
        var todos = await _client.GetAllAsync();

        return Ok(todos);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ExternalTodo>> Get(int id)
    {
        var todo = await _client.GetTodoAsync(id);
        return todo is null ? NotFound() : todo;
    }
}