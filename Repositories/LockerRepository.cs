using Microsoft.Data.SqlClient;
using LockerManagementSystem.Models;

namespace LockerManagementSystem.Repositories;

public class LockerRepository : ILockerRepository
{
    // Store the database connection string
    private readonly string _connectionString;

    
    // Constructor to get the connection string from app settings
    public LockerRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found");
    }

    
    // Get a locker by its id
    public async Task<Locker?> GetByIdAsync(int lockerId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "SELECT LockerId, LockerNumber, Location, Size, Status, CreatedAt FROM Lockers WHERE LockerId = @LockerId",
            connection);
        
        command.Parameters.AddWithValue("@LockerId", lockerId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapToLocker(reader);
        }
        
        return null;
    }

    
    //Add new locker
    public async Task<int> CreateAsync(Locker locker)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"INSERT INTO Lockers (LockerNumber, Location, Size, Status, CreatedAt) 
              VALUES (@LockerNumber, @Location, @Size, @Status, @CreatedAt);
              SELECT CAST(SCOPE_IDENTITY() as int);",
            connection);
        
        command.Parameters.AddWithValue("@LockerNumber", locker.LockerNumber);
        command.Parameters.AddWithValue("@Location", locker.Location);
        command.Parameters.AddWithValue("@Size", locker.Size);
        command.Parameters.AddWithValue("@Status", locker.Status);
        command.Parameters.AddWithValue("@CreatedAt", locker.CreatedAt);
        
        await connection.OpenAsync();
        var lockerId = await command.ExecuteScalarAsync();
        
        return Convert.ToInt32(lockerId);
    }

    
    //Update locker
    public async Task<bool> UpdateAsync(Locker locker)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"UPDATE Lockers 
              SET LockerNumber = @LockerNumber, 
                  Location = @Location, 
                  Size = @Size, 
                  Status = @Status 
              WHERE LockerId = @LockerId",
            connection);
        
        command.Parameters.AddWithValue("@LockerId", locker.LockerId);
        command.Parameters.AddWithValue("@LockerNumber", locker.LockerNumber);
        command.Parameters.AddWithValue("@Location", locker.Location);
        command.Parameters.AddWithValue("@Size", locker.Size);
        command.Parameters.AddWithValue("@Status", locker.Status);
        
        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        
        return rowsAffected > 0;
    }

    //Remove locker
    public async Task<bool> DeleteAsync(int lockerId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "DELETE FROM Lockers WHERE LockerId = @LockerId",
            connection);
        
        command.Parameters.AddWithValue("@LockerId", lockerId);
        
        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        
        return rowsAffected > 0;
    }

    
    //Get paginated list of all lockers
    public async Task<List<Locker>> GetAllAsync(int page, int pageSize)
    {
        var lockers = new List<Locker>();
        var offset = (page - 1) * pageSize;
        
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"SELECT LockerId, LockerNumber, Location, Size, Status, CreatedAt 
              FROM Lockers 
              ORDER BY LockerId 
              OFFSET @Offset ROWS 
              FETCH NEXT @PageSize ROWS ONLY",
            connection);
        
        command.Parameters.AddWithValue("@Offset", offset);
        command.Parameters.AddWithValue("@PageSize", pageSize);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            lockers.Add(MapToLocker(reader));
        }
        
        return lockers;
    }

    
    //Get total count of all lockers
    public async Task<int> GetTotalCountAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("SELECT COUNT(*) FROM Lockers", connection);
        
        await connection.OpenAsync();
        var count = (int)await command.ExecuteScalarAsync()!;
        
        return count;
    }

    
    //Check if locker is available
    public async Task<List<Locker>> GetAvailableLockersAsync()
    {
        var lockers = new List<Locker>();
        
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            "SELECT LockerId, LockerNumber, Location, Size, Status, CreatedAt FROM Lockers WHERE Status = 'Available'",
            connection);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            lockers.Add(MapToLocker(reader));
        }
        
        return lockers;
    }

    private Locker MapToLocker(SqlDataReader reader)
    {
        return new Locker
        {
            LockerId = reader.GetInt32(reader.GetOrdinal("LockerId")),
            LockerNumber = reader.GetString(reader.GetOrdinal("LockerNumber")),
            Location = reader.GetString(reader.GetOrdinal("Location")),
            Size = reader.GetString(reader.GetOrdinal("Size")),
            Status = reader.GetString(reader.GetOrdinal("Status")),
            CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt"))
        };
    }

}