using TaskFlowAPI.Application.DTOs.Requests;
using TaskFlowAPI.Application.DTOs.Responses;

namespace TaskFlowAPI.Application.Interfaces;

public interface ITaskService
{
    Task<TaskResponse> CreateAsync(CreateTaskRequest request);
    Task<IEnumerable<TaskResponse>> GetAllAsync();
    Task<TaskResponse> GetByIdAsync(Guid id);
    Task<TaskResponse> UpdateAsync(Guid id, UpdateTaskRequest request);
    Task<TaskResponse> MarkAsCompletedAsync(Guid id);

    Task DeleteAsync(Guid id);
}