using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TaskForge.Api.Models;
using TaskForge.Application.Abstractions;
using TaskForge.Application.Tasks;
using TaskForge.Domain.Enums;

namespace TaskForge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly CreateTaskHandler _createTaskHandler;
    private readonly StartTaskHandler _startTaskHandler;
    private readonly CompleteTaskHandler _completeTaskHandler;
    private readonly ITaskRepository _taskRepository;

    public TasksController(
        CreateTaskHandler createTaskHandler,
        StartTaskHandler startTaskHandler,
        CompleteTaskHandler completeTaskHandler,
        ITaskRepository taskRepository
        )
    {
        _createTaskHandler = createTaskHandler;
        _startTaskHandler = startTaskHandler;
        _completeTaskHandler = completeTaskHandler;
        _taskRepository = taskRepository;
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskRequest request)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;

        var command = new CreateTaskCommand(
            request.Title,
            request.Description,
            request.AssigneeUserId,
            userId,
            role
        );

        var taskId = await _createTaskHandler.HandleAsync(command);

        return Ok(new { taskId });
    }

    [HttpPost("{id}/start")]
    public async Task<IActionResult> Start(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;

        await _startTaskHandler.HandleAsync(
            new StartTaskCommand(id, userId, role)
        );

        return Ok();
    }

    [HttpPost("{id}/complete")]
    public async Task<IActionResult> Complete(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;

        await _completeTaskHandler.HandleAsync(
            new CompleteTaskCommand(id, userId, role)
        );

        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;

        if (role == UserRole.Admin.ToString())
        {
            var allTasks = await _taskRepository.GetAllAsync();
            return Ok(allTasks);
        }

        var userTasks = await _taskRepository.GetByAssigneeIdAsync(userId);
        return Ok(userTasks);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var role = User.FindFirstValue(ClaimTypes.Role)!;

        var task = await _taskRepository.GetByIdAsync(id);

        if (task is null)
            return NotFound();

        if (role != UserRole.Admin.ToString() &&
            task.AssigneeUserId != userId &&
            task.CreatedByUserId != userId)
        {
            return Forbid();
        }

        return Ok(task);
    }
}