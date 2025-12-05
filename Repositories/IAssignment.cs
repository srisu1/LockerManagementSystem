using LockerManagementSystem.Models;

namespace LockerManagementSystem.Repositories;

public interface IAssignmentRepository
{
    
    // Get a locker assignment by id
    Task<LockerAssignment?> GetByIdAsync(int assignmentId);
    
    // Add a new locker assignment
    Task<int> CreateAsync(LockerAssignment assignment);
    
    // Update locker assignment
    Task<bool> UpdateAsync(LockerAssignment assignment);
    
    // Get all locker assignments of a user
    Task<List<LockerAssignment>> GetUserAssignmentsAsync(int userId);
    
    // Get current active assignments of a locker
    Task<LockerAssignment?> GetActiveAssignmentForLockerAsync(int lockerId);
    
    // Get current active assignments of a user
    Task<LockerAssignment?> GetActiveAssignmentForUserAsync(int userId);
    
    //Get a paginated list of all locker assignments
    Task<List<LockerAssignment>> GetAllAsync(int page, int pageSize);
    
    //Total count of all lockers in use
    Task<int> GetTotalCountAsync();
}