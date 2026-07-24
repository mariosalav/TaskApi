
using TaskApi.ExternalDtos;

namespace TaskApi.Clients;

public interface IExternalTodoClient
{
    Task<ExternalTodo?> GetTodoAsync(int id);
    Task<List<ExternalTodo>> GetAllAsync();
}