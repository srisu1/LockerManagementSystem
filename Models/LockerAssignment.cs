namespace LockerManagementSystem.Models;

public class LockerAssignment
{
    public int AssignmentId { get; set; }
    public int UserId { get; set; }
    public int LockerId { get; set; }
    public DateTime AssignedOn { get; set; }
    public DateTime? ReleasedOn { get; set; }
    public string Status { get; set; } = "Active";
    
    public User? User { get; set; }
    public Locker? Locker { get; set; }
}