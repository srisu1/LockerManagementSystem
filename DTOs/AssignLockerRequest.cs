using System.ComponentModel.DataAnnotations;
namespace LockerManagementSystem.DTOs;

public class AssignLockerRequest
{
    [Required]
    public int LockerId { get; set; }
}