using Microsoft.AspNetCore.Mvc;
using WeatherAlert.API.DTOs;
using WeatherAlert.API.Services;

namespace WeatherAlert.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto request)
    {
        var response = await _authService.RegisterAsync(request);
        return response == null 
            ? BadRequest(new { message = "User already exists" })
            : Ok(response);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto request)
    {
        var response = await _authService.LoginAsync(request);
        return response == null
            ? Unauthorized(new { message = "Invalid credentials" })
            : Ok(response);
    }
}