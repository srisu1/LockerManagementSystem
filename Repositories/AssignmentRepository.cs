using Microsoft.Data.SqlClient;
using LockerManagementSystem.Models;

namespace LockerManagementSystem.Repositories;

public class AssignmentRepository : IAssignmentRepository
{
    // Store the database connection string
    private readonly string _connectionString;

    // Constructor to get connection string from configuration
    public AssignmentRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string not found");
    }

    
    // Get a locker assignment by id
    public async Task<LockerAssignment?> GetByIdAsync(int assignmentId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"SELECT AssignmentId, UserId, LockerId, AssignedOn, ReleasedOn, Status 
              FROM LockerAssignments 
              WHERE AssignmentId = @AssignmentId",
            connection);
        
        command.Parameters.AddWithValue("@AssignmentId", assignmentId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapToAssignment(reader);
        }
        
        return null;
    }
    
    
    // Add a new locker assignment
    public async Task<int> CreateAsync(LockerAssignment assignment)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"INSERT INTO LockerAssignments (UserId, LockerId, AssignedOn, ReleasedOn, Status) 
              VALUES (@UserId, @LockerId, @AssignedOn, @ReleasedOn, @Status);
              SELECT CAST(SCOPE_IDENTITY() as int);",
            connection);
        
        command.Parameters.AddWithValue("@UserId", assignment.UserId);
        command.Parameters.AddWithValue("@LockerId", assignment.LockerId);
        command.Parameters.AddWithValue("@AssignedOn", assignment.AssignedOn);
        command.Parameters.AddWithValue("@ReleasedOn", (object?)assignment.ReleasedOn ?? DBNull.Value);
        command.Parameters.AddWithValue("@Status", assignment.Status);
        
        await connection.OpenAsync();
        var assignmentId = await command.ExecuteScalarAsync();
        
        return Convert.ToInt32(assignmentId);
    }
    
    // Update locker assignment

    public async Task<bool> UpdateAsync(LockerAssignment assignment)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"UPDATE LockerAssignments 
              SET UserId = @UserId, 
                  LockerId = @LockerId, 
                  AssignedOn = @AssignedOn, 
                  ReleasedOn = @ReleasedOn, 
                  Status = @Status 
              WHERE AssignmentId = @AssignmentId",
            connection);
        
        command.Parameters.AddWithValue("@AssignmentId", assignment.AssignmentId);
        command.Parameters.AddWithValue("@UserId", assignment.UserId);
        command.Parameters.AddWithValue("@LockerId", assignment.LockerId);
        command.Parameters.AddWithValue("@AssignedOn", assignment.AssignedOn);
        command.Parameters.AddWithValue("@ReleasedOn", (object?)assignment.ReleasedOn ?? DBNull.Value);
        command.Parameters.AddWithValue("@Status", assignment.Status);
        
        await connection.OpenAsync();
        var rowsAffected = await command.ExecuteNonQueryAsync();
        
        return rowsAffected > 0;
    }

    
    // Get all locker assignments of a user
    public async Task<List<LockerAssignment>> GetUserAssignmentsAsync(int userId)
    {
        var assignments = new List<LockerAssignment>();
        
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"SELECT AssignmentId, UserId, LockerId, AssignedOn, ReleasedOn, Status 
              FROM LockerAssignments 
              WHERE UserId = @UserId 
              ORDER BY AssignedOn DESC",
            connection);
        
        command.Parameters.AddWithValue("@UserId", userId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            assignments.Add(MapToAssignment(reader));
        }
        
        return assignments;
    }

    
    // Get current active assignments of a locker
    public async Task<LockerAssignment?> GetActiveAssignmentForLockerAsync(int lockerId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"SELECT AssignmentId, UserId, LockerId, AssignedOn, ReleasedOn, Status 
              FROM LockerAssignments 
              WHERE LockerId = @LockerId AND Status = 'Active'",
            connection);
        
        command.Parameters.AddWithValue("@LockerId", lockerId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapToAssignment(reader);
        }
        
        return null;
    }

    // Get current active assignments of a user
    public async Task<LockerAssignment?> GetActiveAssignmentForUserAsync(int userId)
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"SELECT AssignmentId, UserId, LockerId, AssignedOn, ReleasedOn, Status 
              FROM LockerAssignments 
              WHERE UserId = @UserId AND Status = 'Active'",
            connection);
        
        command.Parameters.AddWithValue("@UserId", userId);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        if (await reader.ReadAsync())
        {
            return MapToAssignment(reader);
        }
        
        return null;
    }

    
    //Get a paginated list of all locker assignments
    public async Task<List<LockerAssignment>> GetAllAsync(int page, int pageSize)
    {
        var assignments = new List<LockerAssignment>();
        var offset = (page - 1) * pageSize;
        
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand(
            @"SELECT AssignmentId, UserId, LockerId, AssignedOn, ReleasedOn, Status 
              FROM LockerAssignments 
              ORDER BY AssignedOn DESC 
              OFFSET @Offset ROWS 
              FETCH NEXT @PageSize ROWS ONLY",
            connection);
        
        command.Parameters.AddWithValue("@Offset", offset);
        command.Parameters.AddWithValue("@PageSize", pageSize);
        
        await connection.OpenAsync();
        using var reader = await command.ExecuteReaderAsync();
        
        while (await reader.ReadAsync())
        {
            assignments.Add(MapToAssignment(reader));
        }
        
        return assignments;
    }

    //Total count of all lockers in use
    public async Task<int> GetTotalCountAsync()
    {
        using var connection = new SqlConnection(_connectionString);
        using var command = new SqlCommand("SELECT COUNT(*) FROM LockerAssignments", connection);
        
        await connection.OpenAsync();
        var count = (int)await command.ExecuteScalarAsync()!;
        
        return count;
    }

    private LockerAssignment MapToAssignment(SqlDataReader reader)
    {
        return new LockerAssignment
        {
            AssignmentId = reader.GetInt32(reader.GetOrdinal("AssignmentId")),
            UserId = reader.GetInt32(reader.GetOrdinal("UserId")),
            LockerId = reader.GetInt32(reader.GetOrdinal("LockerId")),
            AssignedOn = reader.GetDateTime(reader.GetOrdinal("AssignedOn")),
            ReleasedOn = reader.IsDBNull(reader.GetOrdinal("ReleasedOn")) 
                ? (DateTime?)null 
                : reader.GetDateTime(reader.GetOrdinal("ReleasedOn")),
            Status = reader.GetString(reader.GetOrdinal("Status"))
        };
    }

}