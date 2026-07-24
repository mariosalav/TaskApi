using TaskApi.ExternalDtos;

namespace TaskApi.Clients;

public class ExternalTodoClient : IExternalTodoClient
{
    private readonly HttpClient _http;

    public ExternalTodoClient(HttpClient http)
    {
        _http = http;
    }

    public async Task<ExternalTodo?> GetTodoAsync(int id) => await _http.GetFromJsonAsync<ExternalTodo>($"todos/{id}");
    public async Task<List<ExternalTodo>> GetAllAsync()
    {
        return await _http.GetFromJsonAsync<List<ExternalTodo>>("todos") ?? [];
    }
}