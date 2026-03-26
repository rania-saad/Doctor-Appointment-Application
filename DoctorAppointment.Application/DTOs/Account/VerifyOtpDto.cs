using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// DTO for OTP verification
    /// </summary>
    public class VerifyOtpDto
    {
        [Required(ErrorMessage = "User ID is required")]
        [FromForm(Name = "user_id")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "OTP is required")]
        [Range(1000, 9999, ErrorMessage = "OTP must be a 4-digit number")]
        [FromForm(Name = "otp")]
        public int Otp { get; set; }
    }
}
