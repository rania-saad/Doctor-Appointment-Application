using System.Text.Json.Serialization;

namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// Token validation response DTO
    /// </summary>
    public class TokenValidationDto
    {
        public bool Valid { get; set; }

        [JsonPropertyName("userId")]
        public string? UserId { get; set; }

        public string? Email { get; set; }

        public List<string> Roles { get; set; } = new();
    }
}
