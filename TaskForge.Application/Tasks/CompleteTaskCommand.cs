using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskForge.Application.Tasks
{
    public record CompleteTaskCommand(
        Guid TaskId,
        Guid CurrentUserId,
        string CurrentUserRole
    );
}
