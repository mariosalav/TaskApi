namespace TaskApi.Dtos;

public record TaskResponse(int Id, string Title, bool IsCompleted, DateTime CreatedAt);