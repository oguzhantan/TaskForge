using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskForge.Application.Abstractions;
using TaskForge.Domain.Entities;
using TaskForge.Domain.Enums;

namespace TaskForge.Application.Tasks
{
    public class CreateTaskHandler
    {
        private readonly ITaskRepository _taskRepository;
        private readonly IUserRepository _userRepository;

        public CreateTaskHandler(
        ITaskRepository taskRepository,
        IUserRepository userRepository)
        {
            _taskRepository = taskRepository;
            _userRepository = userRepository;
        }

        public async Task<Guid> HandleAsync(CreateTaskCommand command)
        {
            var isAdmin = command.CurrentUserRole == UserRole.Admin.ToString();

            Guid createdBy = command.CurrentUserId;
            Guid? assignee = command.AssigneeUserId;

            if (!isAdmin)
            {
                // Normal user başkası adına task açamaz
                assignee = command.CurrentUserId;
            }
            else
            {
                if (assignee.HasValue)
                {
                    var exists = await _userRepository.ExistsByEmailAsync(""); // placeholder
                }
            }

            var task = new TaskItem(
            command.Title,
            command.Description,
            createdBy
        );

            if (assignee.HasValue)
                task.Assign(assignee.Value);

            await _taskRepository.AddAsync(task);
            await _taskRepository.SaveChangesAsync();

            return task.Id;
        }
    }
}
