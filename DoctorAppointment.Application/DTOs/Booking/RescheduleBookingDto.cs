using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Booking
{
    public class RescheduleBookingDto
    {
        [Required]
        public DateTime NewBookingDatetime { get; set; }

        [StringLength(500)]
        public string? Reason { get; set; }
    }
}
