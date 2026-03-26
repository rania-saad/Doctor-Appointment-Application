namespace DoctorAppointment.Application.DTOs.Booking
{
    public class BookingListItemDto
    {
        public string Id { get; set; }

        // Patient
        public string PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;

        // Doctor
        public string DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string? DoctorSpecialty { get; set; }

        // Booking
        public DateTime BookingDatetime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public decimal? TotalAmount { get; set; }

        // Timestamps
        public DateTime CreatedAt { get; set; }

        // Computed
        public bool IsUpcoming => BookingDatetime > DateTime.UtcNow && Status != "Cancelled";
        public string TimeSlot => BookingDatetime.ToString("HH:mm");
        public string BookingDate => BookingDatetime.ToString("yyyy-MM-dd");
    }
}
