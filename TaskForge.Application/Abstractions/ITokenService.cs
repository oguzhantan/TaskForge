using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskForge.Domain.Entities;

namespace TaskForge.Application.Abstractions
{
    public interface ITokenService
    {
        string GenerateToken(User user);
    }
}
