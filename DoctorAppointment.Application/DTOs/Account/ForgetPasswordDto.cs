using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Account
{
    public class ForgotPasswordDto
    {
        [Required]
        [EmailAddress]
        [FromForm(Name = "email")]
        public string Email { get; set; } = string.Empty;
    }
}
