using LockerManagementSystem.Models;

namespace LockerManagementSystem.Repositories;

public interface ILockerRepository
{
    //Get a locker by id
    Task<Locker?> GetByIdAsync(int lockerId);
    
    //Add new locker
    Task<int> CreateAsync(Locker locker);
    
    //Update locker
    Task<bool> UpdateAsync(Locker locker);
    
    //Remove locker
    Task<bool> DeleteAsync(int lockerId);
    
    //Get paginated list of all lockers
    Task<List<Locker>> GetAllAsync(int page, int pageSize);
    
    //Get total count of all lockers
    Task<int> GetTotalCountAsync();
    
    //Check if locker is available
    Task<List<Locker>> GetAvailableLockersAsync();
}