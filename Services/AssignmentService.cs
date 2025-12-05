using LockerManagementSystem.Models;
using LockerManagementSystem.Repositories;

namespace LockerManagementSystem.Services;

public class AssignmentService : IAssignmentService
{
    private readonly IAssignmentRepository _assignmentRepository;
    private readonly ILockerRepository _lockerRepository;

    //add two repositories that we need
    public AssignmentService(
        IAssignmentRepository assignmentRepository,
        ILockerRepository lockerRepository)
    {
        _assignmentRepository = assignmentRepository;
        _lockerRepository = lockerRepository;
    }

    public async Task<(bool Success, string Message, int? AssignmentId)> AssignLockerAsync(int userId, int lockerId)
    {
        //1 check if locker exists
        var locker = await _lockerRepository.GetByIdAsync(lockerId);
        if (locker == null)
        {
            return (false, "Locker not found", null);
        }

        //2 check if locker is available
        if (locker.Status != "Available")
        {
            return (false, $"Locker is not available. Current status: {locker.Status}", null);
        }

        //2 check if user already has active assignment
        var existingAssignment = await _assignmentRepository.GetActiveAssignmentForUserAsync(userId);
        if (existingAssignment != null)
        {
            return (false, "You already have an active locker assignment", null);
        }

        //4 check if locker is already assigned to someone else
        var lockerAssignment = await _assignmentRepository.GetActiveAssignmentForLockerAsync(lockerId);
        if (lockerAssignment != null)
        {
            return (false, "This locker is already assigned to another user", null);
        }

        //5 create the assignment
        var assignment = new LockerAssignment
        {
            UserId = userId,
            LockerId = lockerId,
            AssignedOn = DateTime.UtcNow,
            Status = "Active"
        };

        var assignmentId = await _assignmentRepository.CreateAsync(assignment);

        //6 update locker status to "Occupied"
        locker.Status = "Occupied";
        await _lockerRepository.UpdateAsync(locker);

        return (true, "Locker assigned successfully", assignmentId);
    }

    public async Task<(bool Success, string Message)> ReleaseLockerAsync(int userId)
    {
        //1 check if user has an active assignment
        var assignment = await _assignmentRepository.GetActiveAssignmentForUserAsync(userId);
        if (assignment == null)
        {
            return (false, "No active locker assignment found");
        }

        //2 mark assignment as ended
        assignment.ReleasedOn = DateTime.UtcNow;
        assignment.Status = "Ended";
        await _assignmentRepository.UpdateAsync(assignment);

        //3 update locker status back to "Available"
        var locker = await _lockerRepository.GetByIdAsync(assignment.LockerId);
        if (locker != null)
        {
            locker.Status = "Available";
            await _lockerRepository.UpdateAsync(locker);
        }

        return (true, "Locker released successfully");
    }

    public async Task<List<LockerAssignment>> GetUserAssignmentsAsync(int userId)
    {
        return await _assignmentRepository.GetUserAssignmentsAsync(userId);
    }

    public async Task<LockerAssignment?> GetActiveAssignmentAsync(int userId)
    {
        return await _assignmentRepository.GetActiveAssignmentForUserAsync(userId);
    }

    public async Task<(List<LockerAssignment> Assignments, int TotalCount, int TotalPages)> GetAllAssignmentsAsync(int page, int pageSize)
    {
        var assignments = await _assignmentRepository.GetAllAsync(page, pageSize);
        var totalCount = await _assignmentRepository.GetTotalCountAsync();
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return (assignments, totalCount, totalPages);
    }
}