using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Account
{
    public class ConfirmEmailDto
    {
        [Required]
        [FromForm(Name = "user_id")]
        public string UserId { get; set; } = string.Empty;

        [Required]
        [FromForm(Name = "token")]
        public string Token { get; set; } = string.Empty;
    }
}
