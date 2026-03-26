using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Account
{
    public class GoogleAuthDto
    {
        [Required]
        public string IdToken { get; set; } = string.Empty;

        public string? DeviceInfo { get; set; }
    }
}
