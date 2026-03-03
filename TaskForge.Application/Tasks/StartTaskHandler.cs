using TaskForge.Application.Abstractions;
using TaskForge.Domain.Enums;

namespace TaskForge.Application.Tasks;

public class StartTaskHandler
{
    private readonly ITaskRepository _taskRepository;

    public StartTaskHandler(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task HandleAsync(StartTaskCommand command)
    {
        var task = await _taskRepository.GetByIdAsync(command.TaskId);

        if (task is null)
            throw new InvalidOperationException("Task not found.");

        var isAdmin = command.CurrentUserRole == UserRole.Admin.ToString();
        var isAssignee = task.AssigneeUserId == command.CurrentUserId;

        if (!isAdmin && !isAssignee)
            throw new UnauthorizedAccessException("You are not allowed to start this task.");

        task.Start();

        await _taskRepository.SaveChangesAsync();
    }
}