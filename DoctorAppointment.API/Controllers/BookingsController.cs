using DoctorAppointment.Application.DTOs;
using DoctorAppointment.Application.DTOs.Booking;
using DoctorAppointment.Application.DTOs.Pagination;
using DoctorAppointment.Application.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoctorAppointment.API.Controllers
{
    [Route("api/appointments")]
    [ApiController]
    [Authorize]
    public class BookingsController : ControllerBase
    {
        private readonly IBookingService _bookingService;
        private readonly ILogger<BookingsController> _logger;

        public BookingsController(
            IBookingService bookingService,
            ILogger<BookingsController> logger)
        {
            _bookingService = bookingService;
            _logger = logger;
        }

        // ========================================================================
        // BOOK APPOINTMENT ENDPOINT
        // ========================================================================

        /// <summary>
        /// Book a new appointment
        /// POST /api/appointments/book
        /// </summary>
        [HttpPost("book")]
        [ProducesResponseType(typeof(ApiResponse<BookingResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> BookAppointment([FromForm] BookAppointmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Status = false,
                    Message = "Validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                {
                    return Unauthorized(new ApiResponse<object>
                    {
                        Status = false,
                        Message = "User not authenticated"
                    });
                }

                // Create booking DTO with user context
                var createDto = new CreateBookingDto
                {
                    PatientId = dto.PatientId,
                    DoctorId = dto.DoctorId,
                    BookingDatetime = DateTime.Parse($"{dto.Date} {dto.Time}"),
                    PaymentMethod = "Cash" // Default
                };

                var booking = await _bookingService.CreateBookingAsync(createDto);

                return StatusCode(201, new ApiResponse<BookingResponseDto>
                {
                    Status = true,
                    Message = "Appointment booked successfully",
                    Data = booking
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object>
                {
                    Status = false,
                    Message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Status = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error booking appointment");
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = false,
                    Message = "An error occurred while booking the appointment"
                });
            }
        }

        // ========================================================================
        // MY BOOKINGS ENDPOINT
        // ========================================================================

        /// <summary>
        /// Get current user's bookings
        /// GET /api/appointments/my-bookings
        /// </summary>
        [HttpGet("my-bookings")]
        [ProducesResponseType(typeof(ApiResponse<IEnumerable<MyBookingItemDto>>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetMyBookings()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId == null)
                {
                    return Unauthorized(new ApiResponse<object>
                    {
                        Status = false,
                        Message = "User not authenticated"
                    });
                }

                var bookings = await _bookingService.GetUpcomingBookingsAsync(userId);

                if (bookings == null || !bookings.Any())
                {
                    return Ok(new ApiResponse<IEnumerable<MyBookingItemDto>>
                    {
                        Status = true,
                        Message = "No bookings found",
                        Data = Enumerable.Empty<MyBookingItemDto>()
                    });
                }

                var myBookings = bookings.Select(b => new MyBookingItemDto
                {
                    Id = b.Id,
                    Doctor = new DoctorInfoDto
                    {
                        Id = b.DoctorId,
                        Name = b.DoctorName,
                        Image = null, // Add from doctor entity if available
                        Spec = b.DoctorSpecialty,
                        Address = null // Add from doctor entity if available
                    },
                    Date = b.BookingDate,
                    Time = b.TimeSlot,
                    Status = b.Status.ToLower().Replace(" ", "_"),
                    CanReschedule = b.IsUpcoming && (b.Status == "Pending" || b.Status == "Confirmed"),
                    CanCancel = b.IsUpcoming && (b.Status == "Pending" || b.Status == "Confirmed")
                });

                return Ok(new ApiResponse<IEnumerable<MyBookingItemDto>>
                {
                    Status = true,
                    Message = "My bookings retrieved successfully",
                    Data = myBookings
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving my bookings");
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = false,
                    Message = "An error occurred while retrieving bookings"
                });
            }
        }

        // ========================================================================
        // CANCEL APPOINTMENT ENDPOINT
        // ========================================================================

        /// <summary>
        /// Cancel an appointment
        /// POST /api/appointments/{id}/cancel
        /// </summary>
        [HttpPost("{id}/cancel")]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> CancelAppointment(string id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);

                // Check if user has permission to cancel this booking
                if (!CanAccessBooking(booking))
                {
                    return Forbid();
                }

                // Check if booking can be cancelled
                var canCancel = await _bookingService.CanCancelBookingAsync(id);
                if (!canCancel)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Status = false,
                        Message = "This appointment cannot be cancelled at this time"
                    });
                }

                await _bookingService.CancelBookingAsync(id, "Cancelled by patient");

                return Ok(new ApiResponse<object>
                {
                    Status = true,
                    Message = "Appointment cancelled successfully"
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object>
                {
                    Status = false,
                    Message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Status = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cancelling appointment {AppointmentId}", id);
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = false,
                    Message = "An error occurred while cancelling the appointment"
                });
            }
        }

        // ========================================================================
        // RESCHEDULE APPOINTMENT ENDPOINT
        // ========================================================================

        /// <summary>
        /// Reschedule an appointment
        /// POST /api/appointments/{id}/reschedule
        /// </summary>
        [HttpPost("{id}/reschedule")]
        [ProducesResponseType(typeof(ApiResponse<BookingResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> RescheduleAppointment(string id, [FromForm] RescheduleAppointmentDto dto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Status = false,
                    Message = "Validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);

                // Check if user has permission to reschedule this booking
                if (!CanAccessBooking(booking))
                {
                    return Forbid();
                }

                // Check if booking can be rescheduled
                var canReschedule = await _bookingService.CanRescheduleBookingAsync(id);
                if (!canReschedule)
                {
                    return BadRequest(new ApiResponse<object>
                    {
                        Status = false,
                        Message = "This appointment cannot be rescheduled at this time"
                    });
                }

                var rescheduleDto = new RescheduleBookingDto
                {
                    NewBookingDatetime = DateTime.Parse($"{dto.AppointmentDate} {dto.AppointmentTime}"),
                    Reason = "Rescheduled by patient"
                };

                var result = await _bookingService.RescheduleBookingAsync(id, rescheduleDto);

                return Ok(new ApiResponse<BookingResponseDto>
                {
                    Status = true,
                    Message = "Appointment rescheduled successfully",
                    Data = result
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new ApiResponse<object>
                {
                    Status = false,
                    Message = ex.Message
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ApiResponse<object>
                {
                    Status = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error rescheduling appointment {AppointmentId}", id);
                return StatusCode(500, new ApiResponse<object>
                {
                    Status = false,
                    Message = "An error occurred while rescheduling the appointment"
                });
            }
        }

        // ========================================================================
        // ADMIN/DOCTOR ENDPOINTS (Keep existing endpoints for other roles)
        // ========================================================================

        /// <summary>
        /// Get all bookings with filtering and pagination (Admin/Doctor)
        /// </summary>
        [HttpGet]
        [Authorize(Roles = "Admin,Doctor")]
        [ProducesResponseType(typeof(PagedResult<BookingListItemDto>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllBookings([FromQuery] BookingQueryDto query)
        {
            try
            {
                var result = await _bookingService.GetAllBookingsAsync(query);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all bookings");
                return StatusCode(500, new { message = "An error occurred while retrieving bookings" });
            }
        }

        /// <summary>
        /// Get booking by ID (Admin/Doctor/Patient who owns the booking)
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(BookingResponseDto), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetBookingById(string id)
        {
            try
            {
                var booking = await _bookingService.GetBookingByIdAsync(id);

                if (!CanAccessBooking(booking))
                {
                    return Forbid();
                }

                return Ok(booking);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting booking {BookingId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the booking" });
            }
        }

        // ========================================================================
        // HELPER METHODS
        // ========================================================================

        private string? GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        private bool CanAccessBooking(BookingResponseDto booking)
        {
            if (User.IsInRole("Admin"))
                return true;

            var userId = GetCurrentUserId();
            if (userId == null)
                return false;

            // Check if user is the patient who owns this booking
            // You'll need to implement proper user-to-patient mapping
            // For now, this is a placeholder
            return true;
        }
    }

}