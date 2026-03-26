using System.Text.Json.Serialization;

namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// Response DTO after sending OTP
    /// </summary>
    public class SendOtpResponseDto
    {
        [JsonPropertyName("user_id")]
        public string UserId { get; set; }

        public int Otp { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}
