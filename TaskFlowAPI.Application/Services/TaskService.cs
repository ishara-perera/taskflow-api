using TaskFlowAPI.Application.Exceptions;
using TaskFlowAPI.Application.DTOs.Requests;
using TaskFlowAPI.Application.DTOs.Responses;
using TaskFlowAPI.Application.Interfaces;
using TaskFlowAPI.Domain.Entities;
using TaskFlowAPI.Domain.Enums;
using TaskFlowAPI.Domain.Exceptions;

namespace TaskFlowAPI.Application.Services;

public class TaskService(ITaskRepository repository) : ITaskService
{
    public async Task<TaskResponse> CreateAsync(CreateTaskRequest request)
    {
        if (!Enum.TryParse<Priority>(request.Priority, true, out var priority))
            throw new DomainException("Invalid priority value. Allowed values are Low, Medium, High.");
        
        var task = new TaskItem(request.Title, request.Description, request.DueDate, priority);
        var createdTask = await repository.CreateAsync(task);

        return new TaskResponse
        {
            Id = createdTask.Id,
            Title = createdTask.Title,
            Description = createdTask.Description,
            DueDate = createdTask.DueDate,
            Priority = createdTask.Priority.ToString(),
            IsCompleted = createdTask.IsCompleted
        };
    }

    public async Task<IEnumerable<TaskResponse>> GetAllAsync()
    {
        var tasks = await repository.GetAllAsync();

        return tasks.Select(task => new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Priority = task.Priority.ToString(),
            IsCompleted = task.IsCompleted
        });
    }

    public async Task<TaskResponse> GetByIdAsync(Guid id)
    {
        var task = await repository.GetByIdAsync(id);

        if (task is null)
            throw new TaskNotFoundException("Task not found!");

        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            DueDate = task.DueDate,
            Priority = task.Priority.ToString(),
            IsCompleted = task.IsCompleted
        };
    }

    public async Task<TaskResponse> UpdateAsync(Guid id, UpdateTaskRequest request)
    {
        var task = await repository.GetByIdAsync(id);

        if (task is null)
            throw new TaskNotFoundException("Task not found!");

        if (!Enum.TryParse<Priority>(request.Priority, true, out var priority))
            throw new DomainException("Invalid priority value. Allowed values are Low, Medium, High.");

        task.Update(request.Title, request.Description, request.DueDate, priority);

        var updatedTask = await repository.UpdateAsync(task);

        return new TaskResponse
        {
            Id = updatedTask.Id,
            Title = updatedTask.Title,
            Description = updatedTask.Description,
            DueDate = updatedTask.DueDate,
            Priority = updatedTask.Priority.ToString(),
            IsCompleted = updatedTask.IsCompleted
        };
    }

    public async Task<TaskResponse> MarkAsCompletedAsync(Guid id)
    {
        var task = await repository.GetByIdAsync(id);

        if (task is null)
            throw new TaskNotFoundException("Task not found!");

        task.MarkAsCompleted();

        var updatedTask = await repository.UpdateAsync(task);

        return new TaskResponse
        {
            Id = updatedTask.Id,
            Title = updatedTask.Title,
            Description = updatedTask.Description,
            DueDate = updatedTask.DueDate,
            Priority = updatedTask.Priority.ToString(),
            IsCompleted = updatedTask.IsCompleted
        };
    }

    public async Task DeleteAsync(Guid id)
    {
        var task = await repository.GetByIdAsync(id);

        if (task is null)
            throw new TaskNotFoundException("Task not found!");
        await repository.DeleteAsync(id);
    }
}