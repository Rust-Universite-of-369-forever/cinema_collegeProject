
using CinemaBooking.Data;
using CinemaBooking.DTO;
using CinemaBooking.Models;
using CinemaBooking.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CinemaBooking.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly CinemaDbContext _context;
    private readonly JwtTokenService _tokenService;
    private readonly IPasswordHasher<User> _passwordHasher;

    public AuthController(
        CinemaDbContext context,
        JwtTokenService tokenService,
        IPasswordHasher<User> passwordHasher)
    {
        _context = context;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    // POST: api/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Username == dto.Username);

        if (user == null)
        {
            return Unauthorized(new
            {
                message = "Неверный логин или пароль."
            });
        }

        var verificationResult = _passwordHasher.VerifyHashedPassword(
            user,
            user.PasswordHash,
            dto.Password
        );

        if (verificationResult == PasswordVerificationResult.Failed)
        {
            return Unauthorized(new
            {
                message = "Неверный логин или пароль."
            });
        }

        var token = _tokenService.GenerateToken(user);

        return Ok(new
        {
            message = "Авторизация успешна.",
            username = user.Username,
            token
        });
    }
}
