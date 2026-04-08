using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.Infrastructure.Data;
using TaskFlowAPI.Application.Interfaces;
using TaskFlowAPI.Domain.Entities;

namespace TaskFlowAPI.Infrastructure.Repositories;

public class TaskRepository(AppDbContext context) : ITaskRepository
{
    public async Task<TaskItem> CreateAsync(TaskItem task)
    {
        await context.Tasks.AddAsync(task);
        await context.SaveChangesAsync();
        return task;
    }

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await context.Tasks.ToListAsync();
    }

    public async Task<TaskItem?> GetByIdAsync(Guid id)
    {
        return await context.Tasks.FindAsync(id);
    }

    public async Task<TaskItem> UpdateAsync(TaskItem task)
    {
        context.Tasks.Update(task);
        await context.SaveChangesAsync();
        return task;
    }

    public async Task DeleteAsync(Guid id)
    {
        var task = await context.Tasks.FindAsync(id);

        if (task is not null)
        {
            context.Tasks.Remove(task);
            await context.SaveChangesAsync();
        }
    }
}