namespace DoctorAppointment.Application.DTOs.Booking
{
    public class BookingResponseDto
    {
        public string Id { get; set; }

        // Patient Information
        public string PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public string PatientEmail { get; set; } = string.Empty;
        public string? PatientMobileNumber { get; set; }

        // Doctor Information
        public string DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string? DoctorSpecialty { get; set; }
        public string? DoctorClinicAddress { get; set; }

        // Booking Details
        public DateTime BookingDatetime { get; set; }
        public string Status { get; set; } = string.Empty;
        public string PaymentStatus { get; set; } = string.Empty;
        public string PaymentMethod { get; set; } = string.Empty;

        // Financial
        public decimal? TotalAmount { get; set; }

        // Additional Information
        public string? CancellationReason { get; set; }

        // Timestamps
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Computed Properties
        public bool CanCancel => Status == "Pending" || Status == "Confirmed";
        public bool CanReschedule => Status == "Pending" || Status == "Confirmed";
        public bool IsUpcoming => BookingDatetime > DateTime.UtcNow && Status != "Cancelled";
        public int DaysUntilAppointment => (BookingDatetime.Date - DateTime.UtcNow.Date).Days;
    }
}
