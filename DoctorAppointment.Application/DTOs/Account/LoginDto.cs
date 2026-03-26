using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// DTO for user login with phone and password
    /// </summary>
    public class LoginDto
    {
        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone format")]
        [FromForm(Name = "phone")]
        public string Phone { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        [FromForm(Name = "password")]
        public string Password { get; set; } = string.Empty;
    }
}
