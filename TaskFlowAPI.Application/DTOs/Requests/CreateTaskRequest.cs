namespace TaskFlowAPI.Application.DTOs.Requests;

public class CreateTaskRequest
{
    public string Title { get; set; }
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    public string Priority { get; set; }
}