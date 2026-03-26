using System.Text.Json.Serialization;

namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// Response DTO after successful login
    /// </summary>
    public class LoginResponseDto
    {
        public UserProfileDto Data { get; set; } = new();

        public string Token { get; set; } = string.Empty;

        [JsonPropertyName("token_type")]
        public string TokenType { get; set; } = "Bearer";
    }
}
