using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Booking
{
    /// <summary>
    /// DTO for creating a new booking with comprehensive validation
    /// </summary>
    public class CreateBookingDto
    {
        [Required(ErrorMessage = "Patient ID is required")]
        [FromForm(Name = "patient_id")]
        public string PatientId { get; set; }

        [Required(ErrorMessage = "Doctor ID is required")]
        [FromForm(Name = "doctor_id")]
        public string DoctorId { get; set; }

        [Required(ErrorMessage = "Booking date and time is required")]
        [DataType(DataType.DateTime)]
        [FromForm(Name = "booking_datetime")]
        public DateTime BookingDatetime { get; set; }

        [StringLength(1000, ErrorMessage = "Symptoms cannot exceed 1000 characters")]
        [FromForm(Name = "symptoms")]
        public string? Symptoms { get; set; }

        [StringLength(500, ErrorMessage = "Notes cannot exceed 500 characters")]
        [FromForm(Name = "notes")]
        public string? Notes { get; set; }

        [Required(ErrorMessage = "Payment method is required")]
        [RegularExpression("^(Cash|Card|Insurance|Wallet)$",
            ErrorMessage = "Payment method must be Cash, Card, Insurance, or Wallet")]
        [FromForm(Name = "payment_method")]
        public string PaymentMethod { get; set; } = "Cash";
    }
}