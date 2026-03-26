using System.Text.Json.Serialization;

namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// Response DTO after successful registration
    /// </summary>
    public class RegisterResponseDto
    {
        [JsonPropertyName("user_id")]
        public string UserId { get; set; }

        public int Otp { get; set; }
    }
}
