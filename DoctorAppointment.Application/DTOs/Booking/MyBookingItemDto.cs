using System.Text.Json.Serialization;

namespace DoctorAppointment.Application.DTOs.Booking
{
    /// <summary>
    /// DTO for my bookings list item
    /// </summary>
    public class MyBookingItemDto
    {
        public string Id { get; set; }

        public DoctorInfoDto Doctor { get; set; } = new();

        public string Date { get; set; } = string.Empty;

        public string Time { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("can_reschedule")]
        public bool CanReschedule { get; set; }

        [JsonPropertyName("can_cancel")]
        public bool CanCancel { get; set; }
    }
}
