using System.ComponentModel.DataAnnotations;

namespace TaskApi.Dtos;

public record UpdateTaskDto(
    [Required] 
    [StringLength(100, MinimumLength = 3)]
    string Title,
    bool IsCompleted
);