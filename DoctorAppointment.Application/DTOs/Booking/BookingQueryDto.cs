using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.DTOs.Booking
{
    public class BookingQueryDto
    {
        // Pagination
        [Range(1, int.MaxValue, ErrorMessage = "Page number must be at least 1")]
        public int PageNumber { get; set; } = 1;

        [Range(1, 100, ErrorMessage = "Page size must be between 1 and 100")]
        public int PageSize { get; set; } = 10;

        // Filtering
        public string? PatientId { get; set; }
        public string? DoctorId { get; set; }

        [RegularExpression("^(Pending|Confirmed|Completed|Cancelled)?$",
            ErrorMessage = "Status must be Pending, Confirmed, Completed, or Cancelled")]
        public string? Status { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? FromDate { get; set; }

        [DataType(DataType.DateTime)]
        public DateTime? ToDate { get; set; }

        // Search
        [StringLength(100, ErrorMessage = "Search term cannot exceed 100 characters")]
        public string? SearchTerm { get; set; }

        // Sorting
        [RegularExpression("^(BookingDatetime|CreatedAt|Status|Amount)?$",
            ErrorMessage = "Invalid sort field")]
        public string? SortBy { get; set; } = "BookingDatetime";

        public bool SortDescending { get; set; } = true;

        // Validation method
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FromDate.HasValue && ToDate.HasValue && FromDate > ToDate)
            {
                yield return new ValidationResult(
                    "FromDate cannot be greater than ToDate",
                    new[] { nameof(FromDate), nameof(ToDate) });
            }

            if (ToDate.HasValue && ToDate > DateTime.UtcNow.AddYears(1))
            {
                yield return new ValidationResult(
                    "ToDate cannot be more than 1 year in the future",
                    new[] { nameof(ToDate) });
            }
        }
    }
}
