using System.ComponentModel.DataAnnotations;

namespace TaskFlowAPI.Application.DTOs.Requests;

public class UpdateTaskRequest
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;
    
    [StringLength(1000)]
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
    
    [Required]
    [RegularExpression("^(Low|Medium|High)$", ErrorMessage = "Priority must be Low, Medium, or High.")]
    public string Priority { get; set; } = string.Empty;
}