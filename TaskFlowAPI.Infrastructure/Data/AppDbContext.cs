using Microsoft.EntityFrameworkCore;
using TaskFlowAPI.Domain.Entities;

namespace TaskFlowAPI.Infrastructure.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<TaskItem> Tasks { get; set; }
}