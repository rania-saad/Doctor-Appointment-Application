using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Account
{
    public class ChangePasswordDto
    {
        [Required]
        [DataType(DataType.Password)]
        [FromForm(Name = "current_password")]
        public string CurrentPassword { get; set; } = string.Empty;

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
