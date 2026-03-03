namespace TaskForge.Api.Models
{
    public record CreateTaskRequest(
        string Title,
        string? Description,
        Guid? AssigneeUserId
    );
}
