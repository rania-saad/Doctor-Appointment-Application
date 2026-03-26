using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// DTO for user registration with form data
    /// </summary>
    public class RegisterDto
    {
        [Required(ErrorMessage = "Name is required")]
        [MinLength(3, ErrorMessage = "Name must be at least 3 characters long")]
        [FromForm(Name = "name")]
        public string Name { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Invalid email format")]
        [FromForm(Name = "email")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone format")]
        [RegularExpression(@"^01[0-2,5]{1}[0-9]{8}$", ErrorMessage = "Phone must be a valid Egyptian number")]
        [FromForm(Name = "phone")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [MinLength(8, ErrorMessage = "Password must be at least 8 characters long")]
        [DataType(DataType.Password)]
        [FromForm(Name = "password")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password confirmation is required")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [FromForm(Name = "password_confirmation")]
        public string PasswordConfirmation { get; set; } = string.Empty;

        [FromForm(Name = "gender")]
        public string? Gender { get; set; }

        [FromForm(Name = "profile_photo")]
        public string? ProfilePhoto { get; set; }

        [FromForm(Name = "birth_date")]
        public DateTime? BirthOfDate { get; set; }
    }
}
