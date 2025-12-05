using LockerManagementSystem.DTOs;
using LockerManagementSystem.Models;

namespace LockerManagementSystem.Services;

public interface ILockerService
{
    //create a new locker
    Task<(bool Success, string Message, int? LockerId)> CreateLockerAsync(CreateLockerRequest request);
    
    //update already existing locker
    Task<(bool Success, string Message)> UpdateLockerAsync(int lockerId, CreateLockerRequest request);
    
    //delete locker
    Task<(bool Success, string Message)> DeleteLockerAsync(int lockerId);
    
    //get a locker by ID
    Task<Locker?> GetLockerByIdAsync(int lockerId);
    
    //get all lockers with pagination
    Task<(List<Locker> Lockers, int TotalCount, int TotalPages)> GetAllLockersAsync(int page, int pageSize);
    
    //get only available lockers
    Task<List<Locker>> GetAvailableLockersAsync();
}