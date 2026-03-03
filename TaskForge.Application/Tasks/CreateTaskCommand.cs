using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskForge.Application.Tasks
{
    public record CreateTaskCommand(
            string Title,
            string? Description,
            Guid? AssigneeUserId,
            Guid CurrentUserId,
            string CurrentUserRole
    );
}
