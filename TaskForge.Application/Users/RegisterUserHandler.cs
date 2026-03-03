using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TaskForge.Application.Abstractions;
using TaskForge.Domain.Entities;

namespace TaskForge.Application.Users
{
    public class RegisterUserHandler
    {
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;

        public RegisterUserHandler(
            IUserRepository userRepository,
            IPasswordHasher passwordHasher)
        {
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
        }

        public async Task<Guid> HandleAsync(RegisterUserCommand command)
        {
            if (await _userRepository.ExistsByEmailAsync(command.Email))
                throw new InvalidOperationException("Email already exists.");

            var passwordHash = _passwordHasher.Hash(command.Password);

            var user = new User(
                command.Email,
                passwordHash,
                command.Role);

            await _userRepository.AddAsync(user);
            await _userRepository.SaveChangesAsync();

            return user.Id;
        }
    }
}
