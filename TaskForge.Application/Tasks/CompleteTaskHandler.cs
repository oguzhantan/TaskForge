using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskForge.Application.Abstractions;
using TaskForge.Domain.Enums;

namespace TaskForge.Application.Tasks
{
    public class CompleteTaskHandler
    {
        private readonly ITaskRepository _taskRepository;

        public CompleteTaskHandler(ITaskRepository taskRepository)
        {
            _taskRepository = taskRepository;
        }

        public async Task HandleAsync(CompleteTaskCommand command)
        {
            var task = await _taskRepository.GetByIdAsync(command.TaskId);

            if (task is null)
                throw new InvalidOperationException("Task not found.");

            var isAdmin = command.CurrentUserRole == UserRole.Admin.ToString();
            var isAssignee = task.AssigneeUserId == command.CurrentUserId;

            if (!isAdmin && !isAssignee)
                throw new UnauthorizedAccessException("Not allowed.");

            task.Complete();

            await _taskRepository.SaveChangesAsync();
        }
    }
}
