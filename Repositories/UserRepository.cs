using System.Data;
using Microsoft.Data.SqlClient;
using LockerManagementSystem.Models;

namespace LockerManagementSystem.Repositories;

public class UserRepository : IUserRepository
{
    // Store the database connection string
    private readonly string _connectionString;

    
    // Constructor gets the connection string from configuration
    public UserRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found");
    }

    // Get a user by their ID
    public async Task<User?> GetByIdAsync(int userId)
    {
        
        // Create a connection to the database
        using var connection = new SqlConnection(_connectionString);
        
        // SQL command to select the user by ID
        using var command = new SqlCommand(
            "SELECT UserId, FullName, Email, PasswordHash, Role, CreatedAt FROM Users WHERE UserId = @UserId",
            connection);
        
        // Add the ID parameter to prevent SQL injection
        command.Parameters.AddWithValue("@UserId", userId);
        
        
        // Open the database connection
        await connection.OpenAsync();
        
        // Execute the query and get the results
        using var reader = await command.ExecuteReaderAsync();
        
        // If a record is found, map it to a User object
        if (await reader.ReadAsync())
        {
            return MapToUser(reader);
        }
        
        // Return null if no user found
        return null;
    }

    
    // Get a user by their email
    public async Task<User?> GetByEmailAsync(string email)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "SELECT UserId, FullName, Email, PasswordHash, Role, CreatedAt FROM Users WHERE Email = @Email",
            connection);
        
        // Add email parameter to prevent SQL injection
        command.Parameters.AddWithValue("@Email", email);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapToUser(reader);// Convert SQL row to User object
        }
        
        return null;
    }

    
    // Add a new user to the database
    public async Task<int> CreateAsync(User user)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"INSERT INTO Users (FullName, Email, PasswordHash, Role, CreatedAt) 
              VALUES (@FullName, @Email, @PasswordHash, @Role, @CreatedAt);
              SELECT CAST(SCOPE_IDENTITY() as int);",
            connection);
        
        // Add all user details as parameters
        command.Parameters.AddWithValue("@FullName", user.FullName);
        command.Parameters.AddWithValue("@Email", user.Email);
        command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
        command.Parameters.AddWithValue("@Role", user.Role);
        command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
        
        await connection.OpenAsync();
        var userId = await command.ExecuteScalarAsync(); // Execute insert and get ID
        
        return Convert.ToInt32(userId);
    }

    
    // Get all users from the database
    public async Task<List<User>> GetAllAsync()
    {
        var users = new List<User>(); // Create a list to hold users
        
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "SELECT UserId, FullName, Email, PasswordHash, Role, CreatedAt FROM Users",
            connection);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        // Read each row and convert to User object
        while (await reader.ReadAsync())
        {
            users.Add(MapToUser(reader));
        }
        
        return users; // Return the full list
    }

    
    // Check if an email already exists in the database
    public async Task<bool> EmailExistsAsync(string email)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "SELECT COUNT(1) FROM Users WHERE Email = @Email",
            connection);
        
        command.Parameters.AddWithValue("@Email", email);
        
        await connection.OpenAsync();
        var count = (int)await command.ExecuteScalarAsync()!;// Get count of users with this email
        
        return count > 0; // Return true if count > 0

    }

    // Helper method to convert a SQL row into a User object
    private User MapToUser(SqlDataReader reader)
    {
        return new User
        {
            UserId = reader.GetInt32("UserId"),
            FullName = reader.GetString("FullName"),
            Email = reader.GetString("Email"),
            PasswordHash = reader.GetString("PasswordHash"),
            Role = reader.GetString("Role"),
            CreatedAt = reader.GetDateTime("CreatedAt")
        };
    }
}