namespace LockerManagementSystem.Models;

public class Locker
{
    public int LockerId { get; set; }
    public string LockerNumber { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string Size { get; set; } = string.Empty;
    public string Status { get; set; } = "Available";
    public DateTime CreatedAt { get; set; }
}