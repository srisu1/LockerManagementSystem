using LockerManagementSystem.DTOs;
using LockerManagementSystem.Models;
using LockerManagementSystem.Repositories;
using LockerManagementSystem.Helpers;
using BCrypt.Net;

namespace LockerManagementSystem.Services;


public class AuthService : IAuthService
{
    // dependencies this service needs to work
    private readonly IUserRepository _userRepository;
    private readonly JwtHelper _jwtHelper;

    // ASP.NET will automatically provide these when creating AuthService
    public AuthService(IUserRepository userRepository, JwtHelper jwtHelper)
    {
        _userRepository = userRepository;
        _jwtHelper = jwtHelper;
    }

    public async Task<(bool Success, string Message, string? Token)> RegisterAsync(RegisterRequest request)
    {
        // Check if email exists
        if (await _userRepository.EmailExistsAsync(request.Email))
        {
            return (false, "Email already exists", null);
        }

        // Check role as it must be either Admin or User
        if (request.Role != "Admin" && request.Role != "User")
        {
            return (false, "Invalid role as it must be 'Admin' or 'User'", null);
        }

        // Hash the password 
        var passwordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);

        // Create User object
        var user = new User
        {
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = passwordHash,
            Role = request.Role,
            CreatedAt = DateTime.UtcNow  // Use UTC time for consistency
        };

        //Save it to database
        var userId = await _userRepository.CreateAsync(user);
        user.UserId = userId;  // get the auto-generated ID

        //generate JWT token for immediate login
        var token = _jwtHelper.GenerateToken(user);

        // return success
        return (true, "Registration successful", token);
    }

    public async Task<(bool Success, string Message, string? Token)> LoginAsync(LoginRequest request)
    {
        //Find user by email
        var user = await _userRepository.GetByEmailAsync(request.Email);
        if (user == null)
        {
            return (false, "Invalid email or password", null);
        }

        // compare hashed password with input
        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return (false, "Invalid email or password", null);
        }

        //generate JWT token
        var token = _jwtHelper.GenerateToken(user);

        return (true, "Login successful", token);
    }
}