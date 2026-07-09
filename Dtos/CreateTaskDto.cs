using System.ComponentModel.DataAnnotations;

namespace TaskApi.Dtos;

public record CreateTaskDto(
    [Required] 
    [StringLength(100, MinimumLength = 3, ErrorMessage = "Title must be between 3 and 100 characters.")]
    string Title,
    bool IsCompleted
);