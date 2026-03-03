using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskForge.Application.Abstractions;
using TaskForge.Domain.Entities;
using TaskForge.Infrastructure.Data;

namespace TaskForge.Infrastructure.Persistence
{
    public class TaskRepository : ITaskRepository
    {
        private readonly AppDbContext _context;
        public TaskRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(TaskItem task)
        {
            await _context.TaskItems.AddAsync(task);
        }

        public async Task<TaskItem?> GetByIdAsync(Guid id)
        {
            return await _context.TaskItems
            .FirstOrDefaultAsync(t => t.Id == id);
            // tracking açık — lifecycle için gerekli
        }
        public async Task<List<TaskItem>> GetAllAsync()
        {
            return await _context.TaskItems
                .OrderByDescending(t => t.CreatedAtUtc)
                .ToListAsync();
        }

        public async Task<List<TaskItem>> GetByAssigneeIdAsync(Guid userId)
        {
            return await _context.TaskItems
                .Where(t => t.AssigneeUserId == userId)
                .OrderByDescending(t => t.CreatedAtUtc)
                .ToListAsync();
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
