using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Booking
{
    /// <summary>
    /// DTO for booking an appointment via form data
    /// </summary>
    public class BookAppointmentDto
    {
        [Required(ErrorMessage = "Doctor ID is required")]
        [FromForm(Name = "doctor_id")]
        public string DoctorId { get; set; }

        [Required(ErrorMessage = "Patient ID is required")]
        [FromForm(Name = "patient_id")]
        public string PatientId { get; set; }

        [Required(ErrorMessage = "Date is required")]
        [RegularExpression(@"^\d{4}-\d{1,2}-\d{1,2}$", ErrorMessage = "Date must be in format YYYY-M-D (e.g., 2025-12-8)")]
        [FromForm(Name = "date")]
        public string Date { get; set; } = string.Empty;

        [Required(ErrorMessage = "Time is required")]
        [RegularExpression(@"^\d{1,2}:\d{2}$", ErrorMessage = "Time must be in format HH:MM (e.g., 14:00)")]
        [FromForm(Name = "time")]
        public string Time { get; set; } = string.Empty;

        /// <summary>
        /// Validates that the date is in the future and time is valid
        /// </summary>
        public void Validate()
        {
            // Parse and validate date
            if (!DateTime.TryParse(Date, out var parsedDate))
            {
                throw new ValidationException("Invalid date format");
            }

            if (parsedDate.Date < DateTime.UtcNow.Date)
            {
                throw new ValidationException("Date must be in the future");
            }

            // Parse and validate time
            if (!TimeSpan.TryParse(Time, out var parsedTime))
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
