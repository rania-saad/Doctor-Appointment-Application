using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Booking
{
    public class CompleteBookingDto
    {
        [StringLength(2000, ErrorMessage = "Diagnosis cannot exceed 2000 characters")]
        public string? Diagnosis { get; set; }

        [StringLength(2000, ErrorMessage = "Prescription cannot exceed 2000 characters")]
        public string? Prescription { get; set; }
    }
}
