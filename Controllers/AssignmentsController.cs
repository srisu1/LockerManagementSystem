using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using LockerManagementSystem.DTOs;
using LockerManagementSystem.Services;
using LockerManagementSystem.Helpers;

namespace LockerManagementSystem.Controllers;

[ApiController]
[Route("api/v{version:apiVersion}/[controller]")]
[ApiVersion("1.0")]
[Authorize]
public class AssignmentsController : ControllerBase
{
    private readonly IAssignmentService _assignmentService;
    private readonly JwtHelper _jwtHelper;

    public AssignmentsController(IAssignmentService assignmentService, JwtHelper jwtHelper)
    {
        _assignmentService = assignmentService;
        _jwtHelper = jwtHelper;
    }

    //GET: api/v1/assignments?page=1&pageSize=10
    [HttpGet]
    [Authorize(Roles = "Admin")]  //only Admins can see all assignments
    public async Task<IActionResult> GetAllAssignments(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1 || pageSize < 1)
        {
            return BadRequest(new { message = "Page and pageSize must be greater than 0" });
        }

        var (assignments, totalCount, totalPages) = await _assignmentService.GetAllAssignmentsAsync(page, pageSize);

        return Ok(new
        {
            data = assignments,
            pagination = new
            {
                currentPage = page,
                pageSize,
                totalCount,
                totalPages
            }
        });
    }

    //POST: api/v1/assignments/assign
    [HttpPost("assign")]
    public async Task<IActionResult> AssignLocker([FromBody] AssignLockerRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        //get userId from JWT token (user doesn't send it, we extract it)
        var userId = _jwtHelper.GetUserIdFromToken(User);
        
        var (success, message, assignmentId) = await _assignmentService.AssignLockerAsync(userId, request.LockerId);

        if (!success)
        {
            return BadRequest(new { message });
        }

        return Ok(new { message, assignmentId });
    }

    //POST: api/v1/assignments/release
    [HttpPost("release")]
    public async Task<IActionResult> ReleaseLocker()
    {
        var userId = _jwtHelper.GetUserIdFromToken(User);
        var (success, message) = await _assignmentService.ReleaseLockerAsync(userId);

        if (!success)
        {
            return BadRequest(new { message });
        }

        return Ok(new { message });
    }

    //GET: api/v1/assignments/my-assignments
    [HttpGet("my-assignments")]
    public async Task<IActionResult> GetMyAssignments()
    {
        var userId = _jwtHelper.GetUserIdFromToken(User);
        var assignments = await _assignmentService.GetUserAssignmentsAsync(userId);

        return Ok(new { data = assignments });
    }

    //GET: api/v1/assignments/my-active-assignment
    [HttpGet("my-active-assignment")]
    public async Task<IActionResult> GetMyActiveAssignment()
    {
        var userId = _jwtHelper.GetUserIdFromToken(User);
        var assignment = await _assignmentService.GetActiveAssignmentAsync(userId);

        if (assignment == null)
        {
            return NotFound(new { message = "No active assignment found" });
        }

        return Ok(new { data = assignment });
    }
}