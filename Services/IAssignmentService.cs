using LockerManagementSystem.Models;

namespace LockerManagementSystem.Services;

public interface IAssignmentService
{
    //assign locker to user
    Task<(bool Success, string Message, int? AssignmentId)> AssignLockerAsync(int userId, int lockerId);
    
    //release locker that user doesnt need anymore
    Task<(bool Success, string Message)> ReleaseLockerAsync(int userId);
    
    //get all locker assignments for a user
    Task<List<LockerAssignment>> GetUserAssignmentsAsync(int userId);
    
    //get current active locker assignment for a user
    Task<LockerAssignment?> GetActiveAssignmentAsync(int userId);
    
    //get all locker assignments with pagination
    Task<(List<LockerAssignment> Assignments, int TotalCount, int TotalPages)> GetAllAssignmentsAsync(int page, int pageSize);
}