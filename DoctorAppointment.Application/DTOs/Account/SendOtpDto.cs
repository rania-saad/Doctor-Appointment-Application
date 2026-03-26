using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// DTO for sending/resending OTP
    /// </summary>
    public class SendOtpDto
    {
        [Required(ErrorMessage = "User ID is required")]
        [FromForm(Name = "user_id")]
        public string UserId { get; set; }

        [Required(ErrorMessage = "Phone is required")]
        [Phone(ErrorMessage = "Invalid phone format")]
        [FromForm(Name = "phone")]
        public string Phone { get; set; } = string.Empty;
    }
}
