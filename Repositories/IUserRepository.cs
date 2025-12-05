using LockerManagementSystem.Models;

namespace LockerManagementSystem.Repositories;

public interface IUserRepository
{
    //Get a user by id
    Task<User?> GetByIdAsync(int userId);
    
    //Get a user by email
    Task<User?> GetByEmailAsync(string email);
    
    //Add new user
    Task<int> CreateAsync(User user);
    
    //Get all users
    Task<List<User>> GetAllAsync();
    
    //Check if email is taken
    Task<bool> EmailExistsAsync(string email);
}