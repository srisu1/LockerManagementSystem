using System.ComponentModel.DataAnnotations;
namespace LockerManagementSystem.DTOs;

public class CreateLockerRequest
{
    [Required(ErrorMessage = "Locker number is required")]
    public string LockerNumber { get; set; } = string.Empty;

    [Required(ErrorMessage = "Location is required")]
    public string Location { get; set; } = string.Empty;

    [Required(ErrorMessage = "Size is required")]
    public string Size { get; set; } = string.Empty;

    public string Status { get; set; } = "Available";
}