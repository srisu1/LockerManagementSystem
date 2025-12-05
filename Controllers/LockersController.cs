using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LockerManagementSystem.DTOs;
using LockerManagementSystem.Services;

namespace LockerManagementSystem.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Authorize]  //requires all endpoints in this controller to have a valid JWT token
public class LockersController : ControllerBase
{
    private readonly ILockerService _lockerService;

    public LockersController(ILockerService lockerService)
    {
        _lockerService = lockerService;
    }

    //GET: api/v1/lockers?page=1&pageSize=10
    [HttpGet]
    [Authorize(Roles = "Admin")]  //only Admins can see all lockers
    public async Task<IActionResult> GetAllLockers(
        [FromQuery] int page = 1,      //default is page 1
        [FromQuery] int pageSize = 10) //default is 10 items per page
    {
        if (page < 1 || pageSize < 1)
        {
            return BadRequest(new { message = "Page and pageSize must be greater than 0" });
        }

        var (lockers, totalCount, totalPages) = await _lockerService.GetAllLockersAsync(page, pageSize);

        return Ok(new
        {
            data = lockers,  //the actual locker data
            pagination = new  //pagination metadata
            {
                currentPage = page,
                pageSize,
                totalCount,
                totalPages
            }
        });
    }

    //GET: api/v1/lockers/available
    [HttpGet("available")]
    public async Task<IActionResult> GetAvailableLockers()
    {
        var lockers = await _lockerService.GetAvailableLockersAsync();
        return Ok(new { data = lockers });
    }

    //GET: api/v1/lockers/5
    [HttpGet("{id}")]
    public async Task<IActionResult> GetLockerById(int id)
    {
        var locker = await _lockerService.GetLockerByIdAsync(id);
        
        if (locker == null)
        {
            return NotFound(new { message = "Locker not found" });
        }

        return Ok(new { data = locker });
    }

    //POST: api/v1/lockers
    [HttpPost]
    [Authorize(Roles = "Admin")]  //only Admins can create lockers
    public async Task<IActionResult> CreateLocker([FromBody] CreateLockerRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (success, message, lockerId) = await _lockerService.CreateLockerAsync(request);

        if (!success)
        {
            return BadRequest(new { message });
        }

        //returns 201 Created with location header (REST best practice)
        return CreatedAtAction(
            nameof(GetLockerById),  //name of the action to get the created resource
            new { id = lockerId },   //route parameters for that action
            new { message, lockerId } //response body
        );
    }

    //PUT: api/v1/lockers/5
    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateLocker(int id, [FromBody] CreateLockerRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var (success, message) = await _lockerService.UpdateLockerAsync(id, request);

        if (!success)
        {
            return NotFound(new { message });
        }

        return Ok(new { message });
    }

    //DELETE: api/v1/lockers/5
    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> DeleteLocker(int id)
    {
        var (success, message) = await _lockerService.DeleteLockerAsync(id);

        if (!success)
        {
            return NotFound(new { message });
        }

        return Ok(new { message });
    }
}