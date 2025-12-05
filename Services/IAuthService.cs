using LockerManagementSystem.DTOs;

namespace LockerManagementSystem.Services;


public interface IAuthService
{
    //for registration
    Task<(bool Success, string Message, string? Token)> RegisterAsync(RegisterRequest request);
    
    //for login
    Task<(bool Success, string Message, string? Token)> LoginAsync(LoginRequest request);
}