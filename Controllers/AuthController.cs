using Microsoft.AspNetCore.Mvc;
using LockerManagementSystem.DTOs;
using LockerManagementSystem.Services;

namespace LockerManagementSystem.Controllers;

[ApiController]  //telling ASP.NET that this is an API controller

[Route("api/v{version:apiVersion}/[controller]")]  //setting the URL path

[ApiVersion("1.0")]  // API versioning as we are on version 1.0


public class AuthController : ControllerBase  // Inherits from ControllerBase for APIs
{
    private readonly IAuthService _authService;  //using authentication service we created before

    //ASP.NET will inject the AuthService automatically
    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    //POST: api/v1/auth/register
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        //1 check if the request data is valid (based on DTO attributes)
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);  //return 400 with errors
        }

        //2 call the service to handle registration
        var (success, message, token) = await _authService.RegisterAsync(request);

        //3 if failure return 400 Bad Request
        if (!success)
        {
            return BadRequest(new { message });
        }

        //4 if success return 200 OK with token
        return Ok(new { message, token });
    }

    //POST: api/v1/auth/login
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (success, message, token) = await _authService.LoginAsync(request);

        if (!success)
        {
            return Unauthorized(new { message });  //401 for login failures
        }

        return Ok(new { message, token });
    }
}