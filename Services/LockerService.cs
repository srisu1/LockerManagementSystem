using LockerManagementSystem.DTOs;
using LockerManagementSystem.Models;
using LockerManagementSystem.Repositories;

namespace LockerManagementSystem.Services;

public class LockerService : ILockerService
{
    private readonly ILockerRepository _lockerRepository;

    public LockerService(ILockerRepository lockerRepository)
    {
        _lockerRepository = lockerRepository;
    }

    public async Task<(bool Success, string Message, int? LockerId)> CreateLockerAsync(CreateLockerRequest request)
    {
        //1 check if size is "Small" "Medium" or "Large" nothing except that
        var validSizes = new[] { "Small", "Medium", "Large" };
        if (!validSizes.Contains(request.Size))
        {
            return (false, "Invalid size. Must be Small, Medium, or Large", null);
        }

        //2 check status of locker
        var validStatuses = new[] { "Available", "Occupied", "Maintenance" };
        if (!validStatuses.Contains(request.Status))
        {
            return (false, "Invalid status. Must be Available, Occupied, or Maintenance", null);
        }

        //3 make locker object
        var locker = new Locker
        {
            LockerNumber = request.LockerNumber,
            Location = request.Location,
            Size = request.Size,
            Status = request.Status,
            CreatedAt = DateTime.UtcNow
        };

        //4 save to db
        var lockerId = await _lockerRepository.CreateAsync(locker);

        return (true, "Locker created successfully", lockerId);
    }

    public async Task<(bool Success, string Message)> UpdateLockerAsync(int lockerId, CreateLockerRequest request)
    {
        //1 check if locker exists
        var existingLocker = await _lockerRepository.GetByIdAsync(lockerId);
        if (existingLocker == null)
        {
            return (false, "Locker not found");
        }

        //2 check size
        var validSizes = new[] { "Small", "Medium", "Large" };
        if (!validSizes.Contains(request.Size))
        {
            return (false, "Invalid size. Must be Small, Medium, or Large");
        }

        //3 check status
        var validStatuses = new[] { "Available", "Occupied", "Maintenance" };
        if (!validStatuses.Contains(request.Status))
        {
            return (false, "Invalid status. Must be Available, Occupied, or Maintenance");
        }

        //4 update locker properties
        existingLocker.LockerNumber = request.LockerNumber;
        existingLocker.Location = request.Location;
        existingLocker.Size = request.Size;
        existingLocker.Status = request.Status;

        //5 save changes
        await _lockerRepository.UpdateAsync(existingLocker);

        return (true, "Locker updated successfully");
    }

    public async Task<(bool Success, string Message)> DeleteLockerAsync(int lockerId)
    {
        //1 check if locker exi
        var locker = await _lockerRepository.GetByIdAsync(lockerId);
        if (locker == null)
        {
            return (false, "Locker not found");
        }

        //2 delete from db
        await _lockerRepository.DeleteAsync(lockerId);

        return (true, "Locker deleted successfully");
    }

    public async Task<Locker?> GetLockerByIdAsync(int lockerId)
    {
        //get from repository
        return await _lockerRepository.GetByIdAsync(lockerId);
    }

    public async Task<(List<Locker> Lockers, int TotalCount, int TotalPages)> GetAllLockersAsync(int page, int pageSize)
    {
        //1 get paginated lockers
        var lockers = await _lockerRepository.GetAllAsync(page, pageSize);
        
        //2 get total count for calculating pages
        var totalCount = await _lockerRepository.GetTotalCountAsync();
        
        //3 calculate total pages
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        return (lockers, totalCount, totalPages);
    }

    public async Task<List<Locker>> GetAvailableLockersAsync()
    {
        //get only available lockers
        return await _lockerRepository.GetAvailableLockersAsync();
    }
}