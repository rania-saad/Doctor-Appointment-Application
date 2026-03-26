namespace DoctorAppointment.Application.DTOs.Booking
{
    /// <summary>
    /// DTO for doctor information in bookings
    /// </summary>
    public class DoctorInfoDto
    {
        public string Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Image { get; set; }

        public string? Spec { get; set; }

        public string? Address { get; set; }
    }
}
