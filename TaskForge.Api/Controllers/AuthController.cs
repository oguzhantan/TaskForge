using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskForge.Application.Abstractions;
using TaskForge.Application.Auth;
using TaskForge.Application.Users;
using TaskForge.Domain.Entities;
using TaskForge.Domain.Enums;
using TaskForge.Infrastructure.Data;
using TaskForge.Infrastructure.Persistence;

namespace TaskForge.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ITokenService _tokenService;
    private readonly AppDbContext _context;   // 👈 EKLEDİK

    public AuthController(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ITokenService tokenService,
        AppDbContext context)                 // 👈 EKLEDİK
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _tokenService = tokenService;
        _context = context;                   // 👈 EKLEDİK
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (!Enum.TryParse<UserRole>(request.Role, true, out var role))
            return BadRequest("Invalid role.");

        if (await _userRepository.ExistsByEmailAsync(request.Email))
            return BadRequest("Email already exists.");

        var passwordHash = _passwordHasher.Hash(request.Password);

        var user = new User(
            request.Email,
            passwordHash,
            role
        );

        await _userRepository.AddAsync(user);
        await _userRepository.SaveChangesAsync();

        return Ok();
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var user = await _userRepository.GetByEmailAsync(request.Email);

        if (user is null)
            return Unauthorized("Invalid credentials.");

        if (!_passwordHasher.Verify(request.Password, user.PasswordHash))
            return Unauthorized("Invalid credentials.");

        var token = _tokenService.GenerateToken(user);

        return Ok(new { token });
    }
}

public record LoginRequest(string Email, string Password);