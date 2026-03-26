using DoctorAppointment.Application.DTOs.Booking;
using DoctorAppointment.Application.DTOs.Pagination;

namespace DoctorAppointment.Application.interfaces
{
    public interface IBookingService
    {
        // CRUD Operations
        Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto);
        Task<BookingResponseDto> GetBookingByIdAsync(string id);
        Task<PagedResult<BookingListItemDto>> GetAllBookingsAsync(BookingQueryDto query);
        Task<BookingResponseDto> UpdateBookingAsync(string id, UpdateBookingDto dto);
        Task DeleteBookingAsync(string id);

        // Status Management
        Task<BookingResponseDto> UpdateBookingStatusAsync(string id, UpdateBookingStatusDto dto);
        Task<BookingResponseDto> ConfirmBookingAsync(string id);
        Task<BookingResponseDto> CancelBookingAsync(string id, string reason);
        Task<BookingResponseDto> CompleteBookingAsync(string id, string? diagnosis, string? prescription);
        Task<BookingResponseDto> RescheduleBookingAsync(string id, RescheduleBookingDto dto);

        // Queries
        Task<IEnumerable<BookingListItemDto>> GetPatientBookingsAsync(string patientId);
        Task<IEnumerable<BookingListItemDto>> GetDoctorBookingsAsync(string doctorId);
        Task<IEnumerable<BookingListItemDto>> GetUpcomingBookingsAsync(string userId);
        Task<BookingStatisticsDto> GetBookingStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null);

        // Validation
        Task<bool> IsTimeSlotAvailableAsync(string doctorId, DateTime bookingDatetime);
        Task<bool> CanCancelBookingAsync(string bookingId);
        Task<bool> CanRescheduleBookingAsync(string bookingId);
    }
}
