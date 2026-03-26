using System.Text.Json.Serialization;

namespace DoctorAppointment.Application.DTOs.Booking
{
    /// <summary>
    /// Enhanced response DTO for booking details
    /// Matches JSON response format from API
    /// </summary>
    public class BookingApiResponseDto
    {
        public string Id { get; set; }

        [JsonPropertyName("doctor_id")]
        public long DoctorId { get; set; }

        [JsonPropertyName("user_id")]
        public long UserId { get; set; }

        [JsonPropertyName("appointment_date")]
        public string AppointmentDate { get; set; } = string.Empty;

        [JsonPropertyName("appointment_time")]
        public string AppointmentTime { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }

        public string Doctor { get; set; } = string.Empty;

        public string Patient { get; set; } = string.Empty;
    }
}
