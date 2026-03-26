using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Account
{
    public class ResetPasswordDto
    {
        [Required]
        [EmailAddress]
        [FromForm(Name = "email")]
        public string Email { get; set; } = string.Empty;

        [Required]
        [FromForm(Name = "token")]
        public string Token { get; set; } = string.Empty;

        [Required]
        [MinLength(8)]
        [DataType(DataType.Password)]
        [FromForm(Name = "new_password")]
        public string NewPassword { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [Compare("NewPassword")]
        [FromForm(Name = "confirm_password")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
