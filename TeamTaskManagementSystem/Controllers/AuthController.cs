using Microsoft.AspNetCore.Mvc;
using TeamTaskManagementSystem.DTOs;
using TeamTaskManagementSystem.Domain.Entities;
using TeamTaskManagementSystem.Services;

namespace TeamTaskManagementSystem.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private static List<ApplicationUser> users = new();
    private readonly AuthService _auth;
    public AuthController(AuthService auth)
    {
        _auth = auth;
    }
    [HttpPost("register")]
    public IActionResult Register(RegisterDto dto)
    {
        var user = new ApplicationUser
        {
            Email = dto.Email,
            FullName = dto.FullName,
            Role = "Developer"
        };
        users.Add(user);
        return Ok(user);
    }
    [HttpPost("login")]
    public IActionResult Login(LoginDto dto)
    {
        var user = users.FirstOrDefault(x => x.Email == dto.Email);
        if (user == null)
            return Unauthorized();
        var token = _auth.GenerateToken(user);
        return Ok(token);
    }
}