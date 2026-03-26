using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Booking
{
    public class CancelBookingDto
    {
        [Required(ErrorMessage = "Cancellation reason is required")]
        [StringLength(500, MinimumLength = 10, ErrorMessage = "Reason must be between 10 and 500 characters")]
        public string Reason { get; set; } = string.Empty;
    }
}
