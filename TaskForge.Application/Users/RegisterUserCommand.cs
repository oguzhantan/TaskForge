using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskForge.Domain.Enums;

namespace TaskForge.Application.Users
{
    public class RegisterUserCommand
    {
        public string Email { get; init; } = default!;
        public string Password { get; init; } = default!;
        public UserRole Role { get; init; } = UserRole.User;
    }
}
