namespace TodoApi.DTOs;

public class CreateTodoDto
{
    public required string Title { get; set; }
    public string? Description { get; set; }
}

public class TodoResponseDto
{
    public int Id { get; set; }
    public required string Title { get; set; }
    public string? Description { get; set; }
    public bool IsCompleted { get; set; }
}
