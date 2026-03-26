using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Booking
{
    /// <summary>
    /// DTO for rescheduling an appointment via form data
    /// </summary>
    public class RescheduleAppointmentDto
    {
        [Required(ErrorMessage = "Appointment date is required")]
        [RegularExpression(@"^\d{4}-\d{1,2}-\d{1,2}$", ErrorMessage = "Date must be in format YYYY-M-D (e.g., 2025-12-9)")]
        public string AppointmentDate { get; set; } = string.Empty;

        [Required(ErrorMessage = "Appointment time is required")]
        [RegularExpression(@"^\d{1,2}:\d{2}$", ErrorMessage = "Time must be in format HH:MM (e.g., 10:00)")]
        public string AppointmentTime { get; set; } = string.Empty;

        /// <summary>
        /// Validates that the date is in the future and time is valid
        /// </summary>
        public void Validate()
        {
            // Parse and validate date
            if (!DateTime.TryParse(AppointmentDate, out var parsedDate))
            {
                throw new ValidationException("Invalid date format");
            }

            if (parsedDate.Date < DateTime.UtcNow.Date)
            {
                throw new ValidationException("Date must be in the future");
            }

            // Parse and validate time
            if (!TimeSpan.TryParse(AppointmentTime, out var parsedTime))
            {
                throw new ValidationException("Invalid time format");
            }

            if (parsedTime.Hours < 0 || parsedTime.Hours > 23 || parsedTime.Minutes < 0 || parsedTime.Minutes > 59)
            {
                throw new ValidationException("Invalid time. Hours must be 0-23 and minutes 0-59");
            }
        }
    }
}
