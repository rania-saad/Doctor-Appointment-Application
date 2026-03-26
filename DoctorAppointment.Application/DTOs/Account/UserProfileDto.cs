using System.Text.Json.Serialization;

namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// User profile DTO matching JSON response format
    /// </summary>
    public class UserProfileDto
    {
        public string Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Email { get; set; } = string.Empty;

        public string Phone { get; set; } = string.Empty;

        [JsonPropertyName("email_verified_at")]
        public DateTime? EmailVerifiedAt { get; set; }

        public string? Image { get; set; }

        [JsonPropertyName("provider_id")]
        public string? ProviderId { get; set; }

        public string? Location { get; set; }

        public bool Status { get; set; }

        public string Gender { get; set; } = "male";

        [JsonPropertyName("bir_of_date")]
        public DateTime? BirOfDate { get; set; }

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }
    }
}
