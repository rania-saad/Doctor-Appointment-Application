using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Booking
{
    public class UpdateBookingDto
    {
        public DateTime? BookingDatetime { get; set; }

        [StringLength(1000)]
        public string? Symptoms { get; set; }

        [StringLength(500)]
        public string? Notes { get; set; }

        public string? Status { get; set; }
    }
}
