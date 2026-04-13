using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.Application.DTOs.Requests;

public class CreateTaskRequest
{
    [Required]
    [StringLength(200, MinimumLength = 3)]
    public string Title { get; set; }
    
    [StringLength(1000)]
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }

    [Required]
    [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High.")]
    public string Priority { get; set; } = string.Empty;
}