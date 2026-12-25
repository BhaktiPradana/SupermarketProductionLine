using System.ComponentModel.DataAnnotations;

namespace InventoryProduction.Models.DTO
{
    public class RegisterRequest
    {
        [Required]
        public string EmployeeBadgeNumber { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string ConfirmPassword { get; set; }
    }

    public class LoginRequest
    {
        [Required]
        public string EmployeeBadgeNumber { get; set; }
        [Required]
        public string Password { get; set; }
    }
}
