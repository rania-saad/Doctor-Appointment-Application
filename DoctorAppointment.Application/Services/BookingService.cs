using DoctorAppointment.Application.DTOs.Booking;
using DoctorAppointment.Application.DTOs.Pagination;
using DoctorAppointment.Application.interfaces;
using DoctorAppointment.Domain.Enum;
using DoctorAppointment.Domain.IRepository;
using DoctorAppointment.Domain.Models;
using Microsoft.Extensions.Caching.Memory;
using Serilog;
using System.Linq.Expressions;

namespace DoctorAppointment.Application.Services
{
    /// <summary>
    /// Enhanced booking service with caching, performance optimization, and comprehensive business logic
    /// Implements repository pattern with clean architecture principles
    /// </summary>
    public class BookingService : IBookingService
    {
        #region Dependencies & Constants

        private readonly IGenericRepository<Booking> _bookingRepository;
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<User> _userRepository;
        private readonly IGenericRepository<DoctorAvailability> _availabilityRepository;
        private readonly IGenericRepository<SearchHistory> _searchHistoryRepository;
        private readonly IMemoryCache _cache;
        private readonly ILogger _logger;

        // Cache configuration constants for maintainability and consistency
        private const int DOCTOR_CACHE_MINUTES = 30;
        private const int PATIENT_CACHE_MINUTES = 30;
        private const int BOOKING_CACHE_MINUTES = 5;
        private const int STATISTICS_CACHE_MINUTES = 15;
        private const int AVAILABILITY_CACHE_MINUTES = 10;

        // Business rule constants
        private const int MIN_BOOKING_HOURS_ADVANCE = 1;
        private const int MAX_BOOKING_DAYS_ADVANCE = 90;
        private const int MIN_CANCELLATION_HOURS = 24;
        private const int SESSION_DURATION_MINUTES = 30;

        #endregion

        #region Constructor

        public BookingService(
            IGenericRepository<Booking> bookingRepository,
            IGenericRepository<Doctor> doctorRepository,
            IGenericRepository<Patient> patientRepository,
            IGenericRepository<User> userRepository,
            IGenericRepository<DoctorAvailability> availabilityRepository,
            IGenericRepository<SearchHistory> searchHistoryRepository,
            IMemoryCache cache,
            ILogger logger)
        {
            _bookingRepository = bookingRepository ?? throw new ArgumentNullException(nameof(bookingRepository));
            _doctorRepository = doctorRepository ?? throw new ArgumentNullException(nameof(doctorRepository));
            _patientRepository = patientRepository ?? throw new ArgumentNullException(nameof(patientRepository));
            _userRepository = userRepository ?? throw new ArgumentNullException(nameof(userRepository));
            _availabilityRepository = availabilityRepository ?? throw new ArgumentNullException(nameof(availabilityRepository));
            _searchHistoryRepository = searchHistoryRepository ?? throw new ArgumentNullException(nameof(searchHistoryRepository));
            _cache = cache ?? throw new ArgumentNullException(nameof(cache));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        #endregion

        #region CRUD Operations

        /// <summary>
        /// Creates a new booking with comprehensive validation and business rules
        /// Flow: Validate → Check Availability → Create → Cache → Log
        /// </summary>
        public async Task<BookingResponseDto> CreateBookingAsync(CreateBookingDto dto)
        {
            var logContext = _logger.ForContext("PatientId", dto.PatientId)
                                    .ForContext("DoctorId", dto.DoctorId)
                                    .ForContext("BookingDateTime", dto.BookingDatetime);

            logContext.Information("📝 Starting booking creation process");

            try
            {
                // ═══════════════════════════════════════════════════════
                // STEP 1: Validate Patient Existence & Status
                // ═══════════════════════════════════════════════════════
                var patient = await GetPatientWithCacheAsync(dto.PatientId);
                if (patient == null)
                {
                    logContext.Warning("❌ Patient not found: {PatientId}", dto.PatientId);
                    throw new KeyNotFoundException($"Patient with ID {dto.PatientId} not found");
                }

                if (!patient.User.IsActive)
                {
                    logContext.Warning("❌ Patient account is inactive: {PatientId}", dto.PatientId);
                    throw new InvalidOperationException("Patient account is not active");
                }

                // ═══════════════════════════════════════════════════════
                // STEP 2: Validate Doctor Existence, Status & Availability
                // ═══════════════════════════════════════════════════════
                var doctor = await GetDoctorWithCacheAsync(dto.DoctorId);
                if (doctor == null)
                {
                    logContext.Warning("❌ Doctor not found: {DoctorId}", dto.DoctorId);
                    throw new KeyNotFoundException($"Doctor with ID {dto.DoctorId} not found");
                }

                if (doctor.Status != DoctorStatus.Approved)
                {
                    logContext.Warning("❌ Doctor is not accepting bookings. Status: {Status}", doctor.Status);
                    throw new InvalidOperationException($"Doctor is not currently accepting bookings. Status: {doctor.Status}");
                }

                if (!doctor.User.IsActive)
                {
                    logContext.Warning("❌ Doctor account is inactive: {DoctorId}", dto.DoctorId);
                    throw new InvalidOperationException("Doctor account is not active");
                }

                // ═══════════════════════════════════════════════════════
                // STEP 3: Validate Booking DateTime Business Rules
                // ═══════════════════════════════════════════════════════
                ValidateBookingDateTime(dto.BookingDatetime);

                // ═══════════════════════════════════════════════════════
                // STEP 4: Check Doctor Availability Schedule
                // ═══════════════════════════════════════════════════════
                var isDoctorAvailable = await IsDoctorAvailableAtTimeAsync(dto.DoctorId, dto.BookingDatetime);
                if (!isDoctorAvailable)
                {
                    logContext.Warning("❌ Doctor not available at requested time");
                    throw new InvalidOperationException("Doctor is not available at the selected time. Please check the doctor's schedule.");
                }

                // ═══════════════════════════════════════════════════════
                // STEP 5: Check Time Slot Availability (No Double Booking)
                // ═══════════════════════════════════════════════════════
                var isSlotAvailable = await IsTimeSlotAvailableAsync(dto.DoctorId, dto.BookingDatetime);
                if (!isSlotAvailable)
                {
                    logContext.Warning("❌ Time slot already booked");
                    throw new InvalidOperationException("The selected time slot is not available");
                }

                // ═══════════════════════════════════════════════════════
                // STEP 6: Validate & Parse Payment Method
                // ═══════════════════════════════════════════════════════
                if (!Enum.TryParse<PaymentMethodType>(dto.PaymentMethod, out var paymentMethod))
                {
                    logContext.Warning("❌ Invalid payment method: {PaymentMethod}", dto.PaymentMethod);
                    throw new InvalidOperationException($"Invalid payment method: {dto.PaymentMethod}");
                }

                // ═══════════════════════════════════════════════════════
                // STEP 7: Create Booking Entity with Sanitized Data
                // ═══════════════════════════════════════════════════════
                var booking = new Booking
                {
                    PatientId = dto.PatientId,
                    DoctorId = dto.DoctorId,
                    BookingDatetime = dto.BookingDatetime,
                    Status = BookingStatus.Pending,
                    PaymentStatus = PaymentStatus.Pending,
                    PaymentMethod = paymentMethod,
                    Amount = doctor.SessionPrice,
                    CreatedAt = DateTime.UtcNow
                };

                // ═══════════════════════════════════════════════════════
                // STEP 8: Persist to Database
                // ═══════════════════════════════════════════════════════
                var createdBooking = await _bookingRepository.AddAsync(booking);

                // ═══════════════════════════════════════════════════════
                // STEP 9: Invalidate Related Caches
                // ═══════════════════════════════════════════════════════
                InvalidateBookingCaches(dto.DoctorId, dto.PatientId);

                // ═══════════════════════════════════════════════════════
                // STEP 10: Track Search History for Analytics
                // ═══════════════════════════════════════════════════════
                await TrackSearchHistoryAsync(dto.PatientId, doctor.Specialty, SearchType.Specialty);

                logContext.Information("✅ Booking created successfully: {BookingId}", createdBooking.Id);

                return await MapToResponseDto(createdBooking);
            }
            catch (Exception ex) when (ex is not KeyNotFoundException && ex is not InvalidOperationException)
            {
                logContext.Error(ex, "💥 Unexpected error creating booking");
                throw;
            }
        }

        /// <summary>
        /// Retrieves booking by ID with caching for performance
        /// Cache Strategy: Cache individual bookings for 5 minutes
        /// </summary>
        public async Task<BookingResponseDto> GetBookingByIdAsync(string id)
        {
            var cacheKey = $"Booking_{id}";

            // Try to get from cache first for performance
            if (_cache.TryGetValue(cacheKey, out BookingResponseDto? cachedBooking) && cachedBooking != null)
            {
                _logger.Information("📦 Retrieved booking from cache: {BookingId}", id);
                return cachedBooking;
            }

            _logger.Information("🔍 Fetching booking from database: {BookingId}", id);

            // Fetch with all necessary relationships in single query (eager loading)
            var booking = await _bookingRepository.GetByIdAsync(id,
                b => b.Patient,
                b => b.Patient.User,
                b => b.Doctor,
                b => b.Doctor.User);

            if (booking == null)
            {
                _logger.Warning("❌ Booking not found: {BookingId}", id);
                throw new KeyNotFoundException($"Booking with ID {id} not found");
            }

            var dto = MapToResponseDtoSync(booking);

            // Cache for 5 minutes with sliding expiration
            _cache.Set(cacheKey, dto, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(BOOKING_CACHE_MINUTES),
                SlidingExpiration = TimeSpan.FromMinutes(2),
                Priority = CacheItemPriority.Normal,
                Size = 1
            });

            return dto;
        }

        /// <summary>
        /// Retrieves paginated bookings with advanced filtering, sorting, and search
        /// Optimized with caching strategy for frequently accessed queries
        /// </summary>
        public async Task<PagedResult<BookingListItemDto>> GetAllBookingsAsync(BookingQueryDto query)
        {
            _logger.Information("📋 Fetching bookings - Page: {Page}, Size: {Size}", query.PageNumber, query.PageSize);

            try
            {
                // Generate cache key based on query parameters
                var cacheKey = $"Bookings_P{query.PageNumber}_S{query.PageSize}_" +
                               $"Pat{query.PatientId}_Doc{query.DoctorId}_" +
                               $"St{query.Status}_From{query.FromDate}_To{query.ToDate}_" +
                               $"Sort{query.SortBy}_{query.SortDescending}";

                // Check cache for this specific query
                if (_cache.TryGetValue(cacheKey, out PagedResult<BookingListItemDto>? cachedResult) && cachedResult != null)
                {
                    _logger.Information("📦 Retrieved bookings from cache");
                    return cachedResult;
                }

                // Build comprehensive filter expression
                var filter = BuildAdvancedFilterExpression(query);

                // Build ordering with default fallback
                var orderBy = BuildOrderByExpression(query);

                // Execute optimized paginated query with includes
                var (items, totalCount) = await _bookingRepository.GetPagedAsync(
                    query.PageNumber,
                    query.PageSize,
                    filter,
                    orderBy,
                    b => b.Patient,
                    b => b.Patient.User,
                    b => b.Doctor,
                    b => b.Doctor.User);

                var result = new PagedResult<BookingListItemDto>
                {
                    Items = items.Select(MapToListItemDto),
                    TotalCount = totalCount,
                    PageNumber = query.PageNumber,
                    PageSize = query.PageSize
                };

                // Cache result for 3 minutes (shorter for list queries)
                _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
                {
                    AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3),
                    SlidingExpiration = TimeSpan.FromMinutes(1),
                    Priority = CacheItemPriority.Normal,
                    Size = 1
                });

                _logger.Information("✅ Retrieved {Count} bookings from {Total} total", items.Count(), totalCount);

                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "💥 Error fetching bookings");
                throw;
            }
        }

        /// <summary>
        /// Updates booking with comprehensive validation and business rules
        /// Only pending bookings can be fully updated
        /// </summary>
        public async Task<BookingResponseDto> UpdateBookingAsync(string id, UpdateBookingDto dto)
        {
            _logger.Information("✏️ Updating booking: {BookingId}", id);

            try
            {
                var booking = await _bookingRepository.GetByIdAsync(id);

                if (booking == null)
                {
                    _logger.Warning("❌ Booking not found: {BookingId}", id);
                    throw new KeyNotFoundException($"Booking with ID {id} not found");
                }

                // Business rule: Only pending bookings can be fully updated
                if (booking.Status != BookingStatus.Pending)
                {
                    _logger.Warning("❌ Cannot update booking with status: {Status}", booking.Status);
                    throw new InvalidOperationException($"Cannot update booking with status: {booking.Status}. Only pending bookings can be modified.");
                }

                // Update booking datetime with validation
                if (dto.BookingDatetime.HasValue)
                {
                    ValidateBookingDateTime(dto.BookingDatetime.Value);

                    // Check doctor availability at new time
                    var isDoctorAvailable = await IsDoctorAvailableAtTimeAsync(booking.DoctorId, dto.BookingDatetime.Value);
                    if (!isDoctorAvailable)
                    {
                        throw new InvalidOperationException("Doctor is not available at the selected time");
                    }

                    // Check if new time slot is available (excluding current booking)
                    var isAvailable = await IsTimeSlotAvailableForUpdateAsync(booking.Id, booking.DoctorId, dto.BookingDatetime.Value);
                    if (!isAvailable)
                    {
                        throw new InvalidOperationException("The selected time slot is not available");
                    }

                    booking.BookingDatetime = dto.BookingDatetime.Value;
                }


                if (!string.IsNullOrEmpty(dto.Status))
                {
                    if (Enum.TryParse<BookingStatus>(dto.Status, out var status))
                    {
                        ValidateStatusTransition(booking.Status, status);
                        booking.Status = status;
                    }
                }

                booking.UpdatedAt = DateTime.UtcNow;

                await _bookingRepository.UpdateAsync(booking);

                // Invalidate caches
                InvalidateBookingCaches(booking.DoctorId, booking.PatientId, id);

                _logger.Information("✅ Booking updated successfully: {BookingId}", id);

                return await MapToResponseDto(booking);
            }
            catch (Exception ex) when (ex is not KeyNotFoundException && ex is not InvalidOperationException)
            {
                _logger.Error(ex, "💥 Error updating booking: {BookingId}", id);
                throw;
            }
        }

        /// <summary>
        /// Deletes booking (Admin only, pending bookings only)
        /// Soft delete preferred in production - this is hard delete
        /// </summary>
        public async Task DeleteBookingAsync(string id)
        {
            _logger.Information("🗑️ Deleting booking: {BookingId}", id);

            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
            {
                _logger.Warning("❌ Booking not found: {BookingId}", id);
                throw new KeyNotFoundException($"Booking with ID {id} not found");
            }

            // Business rule: Only pending bookings can be deleted
            if (booking.Status != BookingStatus.Pending)
            {
                _logger.Warning("❌ Cannot delete booking with status: {Status}", booking.Status);
                throw new InvalidOperationException($"Cannot delete booking with status: {booking.Status}. Use cancel instead.");
            }

            await _bookingRepository.DeleteAsync(id);

            // Invalidate caches
            InvalidateBookingCaches(booking.DoctorId, booking.PatientId, id);

            _logger.Information("✅ Booking deleted successfully: {BookingId}", id);
        }

        #endregion

        #region Status Management

        /// <summary>
        /// Updates booking status with state machine validation
        /// Ensures only valid state transitions occur
        /// </summary>
        public async Task<BookingResponseDto> UpdateBookingStatusAsync(string id, UpdateBookingStatusDto dto)
        {
            _logger.Information("🔄 Updating booking status: {BookingId} → {NewStatus}", id, dto.Status);

            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
            {
                _logger.Warning("❌ Booking not found: {BookingId}", id);
                throw new KeyNotFoundException($"Booking with ID {id} not found");
            }

            if (!Enum.TryParse<BookingStatus>(dto.Status, out var newStatus))
            {
                _logger.Warning("❌ Invalid status: {Status}", dto.Status);
                throw new InvalidOperationException($"Invalid status: {dto.Status}");
            }

            // Validate state transition using state machine
            ValidateStatusTransition(booking.Status, newStatus);

            var oldStatus = booking.Status;
            booking.Status = newStatus;

            // Update status-specific timestamps
            switch (newStatus)
            {
                case BookingStatus.Confirmed:
                    booking.ConfirmedAt = DateTime.UtcNow;
                    break;
                case BookingStatus.Cancelled:
                    booking.CancelledAt = DateTime.UtcNow;
                    booking.CancellationReason = SanitizeInput(dto.CancellationReason);
                    break;
                case BookingStatus.Completed:
                    booking.CompletedAt = DateTime.UtcNow;
                    break;
            }

            booking.UpdatedAt = DateTime.UtcNow;

            await _bookingRepository.UpdateAsync(booking);

            // Invalidate caches
            InvalidateBookingCaches(booking.DoctorId, booking.PatientId, id);

            _logger.Information("✅ Booking status updated: {BookingId} {OldStatus} → {NewStatus}", id, oldStatus, newStatus);

            return await MapToResponseDto(booking);
        }

        /// <summary>
        /// Confirms a pending booking
        /// Typically called by doctor or admin
        /// </summary>
        public async Task<BookingResponseDto> ConfirmBookingAsync(string id)
        {
            _logger.Information("✓ Confirming booking: {BookingId}", id);
            return await UpdateBookingStatusAsync(id, new UpdateBookingStatusDto { Status = "Confirmed" });
        }

        /// <summary>
        /// Cancels booking with business rule validation
        /// Must be at least 24 hours before appointment
        /// </summary>
        public async Task<BookingResponseDto> CancelBookingAsync(string id, string reason)
        {
            _logger.Information("✖ Cancelling booking: {BookingId}", id);

            var canCancel = await CanCancelBookingAsync(id);
            if (!canCancel)
            {
                var booking = await _bookingRepository.GetByIdAsync(id);
                if (booking != null)
                {
                    var hoursUntilBooking = (booking.BookingDatetime - DateTime.UtcNow).TotalHours;
                    if (hoursUntilBooking < MIN_CANCELLATION_HOURS)
                    {
                        throw new InvalidOperationException($"Bookings must be cancelled at least {MIN_CANCELLATION_HOURS} hours in advance");
                    }
                }
                throw new InvalidOperationException("This booking cannot be cancelled");
            }

            return await UpdateBookingStatusAsync(id, new UpdateBookingStatusDto
            {
                Status = "Cancelled",
                CancellationReason = reason
            });
        }

        /// <summary>
        /// Completes booking (Doctor only)
        /// Marks appointment as finished
        /// </summary>
        public async Task<BookingResponseDto> CompleteBookingAsync(string id, string? diagnosis, string? prescription)
        {
            _logger.Information("✓ Completing booking: {BookingId}", id);

            var booking = await _bookingRepository.GetByIdAsync(id);

            if (booking == null)
            {
                throw new KeyNotFoundException($"Booking with ID {id} not found");
            }

            if (booking.Status != BookingStatus.Confirmed)
            {
                throw new InvalidOperationException("Only confirmed bookings can be completed");
            }

            booking.Status = BookingStatus.Completed;
            booking.CompletedAt = DateTime.UtcNow;
            booking.UpdatedAt = DateTime.UtcNow;

            await _bookingRepository.UpdateAsync(booking);

            // Invalidate caches
            InvalidateBookingCaches(booking.DoctorId, booking.PatientId, id);

            _logger.Information("✅ Booking completed: {BookingId}", id);

            return await MapToResponseDto(booking);
        }

        /// <summary>
        /// Reschedules booking to new datetime
        /// Validates new time slot availability
        /// </summary>
        public async Task<BookingResponseDto> RescheduleBookingAsync(string id, RescheduleBookingDto dto)
        {
            _logger.Information("📅 Rescheduling booking: {BookingId} → {NewDateTime}", id, dto.NewBookingDatetime);

            var canReschedule = await CanRescheduleBookingAsync(id);
            if (!canReschedule)
            {
                throw new InvalidOperationException("This booking cannot be rescheduled");
            }

            return await UpdateBookingAsync(id, new UpdateBookingDto
            {
                BookingDatetime = dto.NewBookingDatetime,
                Notes = SanitizeInput(dto.Reason)
            });
        }

        #endregion

        #region Query Operations

        /// <summary>
        /// Gets all bookings for a specific patient
        /// Cached for 5 minutes per patient
        /// </summary>
        public async Task<IEnumerable<BookingListItemDto>> GetPatientBookingsAsync(string patientId)
        {
            var cacheKey = $"PatientBookings_{patientId}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<BookingListItemDto>? cachedBookings) && cachedBookings != null)
            {
                _logger.Information("📦 Retrieved patient bookings from cache: {PatientId}", patientId);
                return cachedBookings;
            }

            _logger.Information("🔍 Fetching patient bookings: {PatientId}", patientId);

            var bookings = await _bookingRepository.FindAsync(
                b => b.PatientId == patientId,
                b => b.Patient,
                b => b.Patient.User,
                b => b.Doctor,
                b => b.Doctor.User);

            var result = bookings.Select(MapToListItemDto).OrderByDescending(b => b.BookingDatetime).ToList();

            _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
            {
                Size = 1,
                SlidingExpiration = TimeSpan.FromMinutes(BOOKING_CACHE_MINUTES),
            });

            return result;
        }

        /// <summary>
        /// Gets all bookings for a specific doctor
        /// Cached for 5 minutes per doctor
        /// </summary>
        public async Task<IEnumerable<BookingListItemDto>> GetDoctorBookingsAsync(string doctorId)
        {
            var cacheKey = $"DoctorBookings_{doctorId}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<BookingListItemDto>? cachedBookings) && cachedBookings != null)
            {
                _logger.Information("📦 Retrieved doctor bookings from cache: {DoctorId}", doctorId);
                return cachedBookings;
            }

            _logger.Information("🔍 Fetching doctor bookings: {DoctorId}", doctorId);

            var bookings = await _bookingRepository.FindAsync(
                b => b.DoctorId == doctorId,
                b => b.Patient,
                b => b.Patient.User,
                b => b.Doctor,
                b => b.Doctor.User);

            var result = bookings.Select(MapToListItemDto).OrderByDescending(b => b.BookingDatetime).ToList();

            _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
            {
                Size = 1,
                SlidingExpiration = TimeSpan.FromMinutes(BOOKING_CACHE_MINUTES),
                AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(2)
            });

            return result;
        }

        /// <summary>
        /// Gets upcoming bookings for current user (patient or doctor)
        /// Real-time data - minimal caching (2 minutes)
        /// </summary>
        public async Task<IEnumerable<BookingListItemDto>> GetUpcomingBookingsAsync(string userId)
        {
            var cacheKey = $"UpcomingBookings_{userId}";

            if (_cache.TryGetValue(cacheKey, out IEnumerable<BookingListItemDto>? cachedBookings) && cachedBookings != null)
            {
                _logger.Information("📦 Retrieved upcoming bookings from cache: {UserId}", userId);
                return cachedBookings;
            }

            _logger.Information("🔍 Fetching upcoming bookings: {UserId}", userId);

            var user = await GetUserWithCacheAsync(userId);
            if (user == null)
            {
                throw new KeyNotFoundException($"User with ID {userId} not found");
            }

            IEnumerable<Booking> bookings;
            var now = DateTime.UtcNow;

            if (user.UserType == UserType.Patient)
            {
                var patient = await _patientRepository.FirstOrDefaultAsync(p => p.UserId == userId);
                if (patient == null)
                {
                    return Enumerable.Empty<BookingListItemDto>();
                }

                bookings = await _bookingRepository.FindAsync(
                    b => b.PatientId == patient.UserId &&
                         b.BookingDatetime > now &&
                         b.Status != BookingStatus.Cancelled,
                    b => b.Doctor,
                    b => b.Doctor.User);
            }
            else if (user.UserType == UserType.Doctor)
            {
                var doctor = await _doctorRepository.FirstOrDefaultAsync(d => d.UserId == userId);
                if (doctor == null)
                {
                    return Enumerable.Empty<BookingListItemDto>();
                }

                bookings = await _bookingRepository.FindAsync(
                    b => b.DoctorId == doctor.UserId &&
                         b.BookingDatetime > now &&
                         b.Status != BookingStatus.Cancelled,
                    b => b.Patient,
                    b => b.Patient.User);
            }
            else
            {
                return Enumerable.Empty<BookingListItemDto>();
            }

            var result = bookings.Select(MapToListItemDto).OrderBy(b => b.BookingDatetime).ToList();

            // Cache for only 2 minutes (frequently changing data)
            _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
            {
                Size = 1,
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(2),
                SlidingExpiration = TimeSpan.FromMinutes(2)
            });

            return result;
        }

        /// <summary>
        /// Gets comprehensive booking statistics with analytics
        /// Cached for 15 minutes (administrative data)
        /// </summary>
        public async Task<BookingStatisticsDto> GetBookingStatisticsAsync(DateTime? fromDate = null, DateTime? toDate = null)
        {
            fromDate ??= DateTime.UtcNow.AddMonths(-1);
            toDate ??= DateTime.UtcNow;

            var cacheKey = $"BookingStats_{fromDate:yyyyMMdd}_{toDate:yyyyMMdd}";

            if (_cache.TryGetValue(cacheKey, out BookingStatisticsDto? cachedStats) && cachedStats != null)
            {
                _logger.Information("📦 Retrieved statistics from cache");
                return cachedStats;
            }

            _logger.Information("📊 Calculating booking statistics: {From} to {To}", fromDate, toDate);

            var bookings = await _bookingRepository.FindAsync(
                b => b.CreatedAt >= fromDate && b.CreatedAt <= toDate);

            var bookingsList = bookings.ToList();

            var stats = new BookingStatisticsDto
            {
                TotalBookings = bookingsList.Count,
                PendingBookings = bookingsList.Count(b => b.Status == BookingStatus.Pending),
                ConfirmedBookings = bookingsList.Count(b => b.Status == BookingStatus.Confirmed),
                CompletedBookings = bookingsList.Count(b => b.Status == BookingStatus.Completed),
                CancelledBookings = bookingsList.Count(b => b.Status == BookingStatus.Cancelled),
                TotalRevenue = bookingsList.Where(b => b.Status == BookingStatus.Completed)
                    .Sum(b => b.Amount),
                PendingRevenue = bookingsList.Where(b => b.Status == BookingStatus.Pending ||
                                                         b.Status == BookingStatus.Confirmed)
                    .Sum(b => b.Amount),
                BookingsByDate = bookingsList
                    .GroupBy(b => b.BookingDatetime.Date)
                    .Select(g => new BookingsByDateDto
                    {
                        Date = g.Key,
                        Count = g.Count(),
                        Revenue = g.Sum(b => b.Amount)
                    })
                    .OrderBy(b => b.Date)
                    .ToList()
            };

            // Cache for 15 minutes
            _cache.Set(cacheKey, stats, new MemoryCacheEntryOptions
            {
                Size = 1,
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(15),
                SlidingExpiration = TimeSpan.FromMinutes(STATISTICS_CACHE_MINUTES)
            });

            _logger.Information("✅ Statistics calculated: {Total} bookings", stats.TotalBookings);

            return stats;
        }

        #endregion

        #region Validation & Business Logic

        /// <summary>
        /// Validates booking datetime against business rules
        /// Rules: Must be future, within advance window, during business hours
        /// </summary>
        private void ValidateBookingDateTime(DateTime bookingDatetime)
        {
            var now = DateTime.UtcNow;

            // Rule 1: Must be in the future
            if (bookingDatetime <= now)
            {
                throw new InvalidOperationException("Booking date must be in the future");
            }

            // Rule 2: Must be at least MIN_BOOKING_HOURS_ADVANCE hours in advance
            var hoursInAdvance = (bookingDatetime - now).TotalHours;
            if (hoursInAdvance < MIN_BOOKING_HOURS_ADVANCE)
            {
                throw new InvalidOperationException($"Bookings must be made at least {MIN_BOOKING_HOURS_ADVANCE} hour(s) in advance");
            }

            // Rule 3: Cannot book too far in advance
            var daysInAdvance = (bookingDatetime - now).TotalDays;
            if (daysInAdvance > MAX_BOOKING_DAYS_ADVANCE)
            {
                throw new InvalidOperationException($"Bookings cannot be made more than {MAX_BOOKING_DAYS_ADVANCE} days in advance");
            }

            // Rule 4: Must be during business hours (8 AM - 8 PM)
            var hour = bookingDatetime.Hour;
            if (hour < 8 || hour >= 20)
            {
                throw new InvalidOperationException("Bookings must be scheduled between 8:00 AM and 8:00 PM");
            }

            // Rule 5: Must be on the hour or half hour
            if (bookingDatetime.Minute != 0 && bookingDatetime.Minute != 30)
            {
                throw new InvalidOperationException("Bookings must be scheduled at the top of the hour or half past");
            }
        }

        /// <summary>
        /// Checks if time slot is available (no conflicting bookings)
        /// Uses 30-minute session buffer
        /// </summary>
        public async Task<bool> IsTimeSlotAvailableAsync(string doctorId, DateTime bookingDatetime)
        {
            _logger.Debug("🔍 Checking time slot availability: Doctor {DoctorId} at {DateTime}", doctorId, bookingDatetime);

            // Calculate session window (30 minutes before and after)
            var sessionStart = bookingDatetime.AddMinutes(-SESSION_DURATION_MINUTES);
            var sessionEnd = bookingDatetime.AddMinutes(SESSION_DURATION_MINUTES);

            // Check for any overlapping bookings
            var conflictingBooking = await _bookingRepository.FirstOrDefaultAsync(
                b => b.DoctorId == doctorId &&
                     b.BookingDatetime >= sessionStart &&
                     b.BookingDatetime < sessionEnd &&
                     b.Status != BookingStatus.Cancelled);

            var isAvailable = conflictingBooking == null;

            _logger.Debug(isAvailable ? "✅ Time slot available" : "❌ Time slot not available");

            return isAvailable;
        }

        /// <summary>
        /// Checks if time slot is available for booking update
        /// Excludes current booking from conflict check
        /// </summary>
        private async Task<bool> IsTimeSlotAvailableForUpdateAsync(string bookingId, string doctorId, DateTime bookingDatetime)
        {
            var sessionStart = bookingDatetime.AddMinutes(-SESSION_DURATION_MINUTES);
            var sessionEnd = bookingDatetime.AddMinutes(SESSION_DURATION_MINUTES);

            var conflictingBooking = await _bookingRepository.FirstOrDefaultAsync(
                b => b.Id != bookingId &&
                     b.DoctorId == doctorId &&
                     b.BookingDatetime >= sessionStart &&
                     b.BookingDatetime < sessionEnd &&
                     b.Status != BookingStatus.Cancelled);

            return conflictingBooking == null;
        }

        /// <summary>
        /// Checks if doctor is available at specific time based on schedule
        /// Uses caching for performance
        /// </summary>
        private async Task<bool> IsDoctorAvailableAtTimeAsync(string doctorId, DateTime bookingDatetime)
        {
            var cacheKey = $"DoctorAvailability_{doctorId}_{bookingDatetime:yyyyMMdd}";

            if (_cache.TryGetValue(cacheKey, out bool cachedAvailability))
            {
                return cachedAvailability;
            }

            var availabilitySchedule = await _availabilityRepository.FirstOrDefaultAsync(
                a => a.DoctorId == doctorId &&
                     a.AvailableDate.Date == bookingDatetime.Date &&
                     a.IsAvailable);

            if (availabilitySchedule == null)
            {
                _cache.Set(cacheKey, false, new MemoryCacheEntryOptions
                {
                    Size = 1,
                    SlidingExpiration = TimeSpan.FromMinutes(AVAILABILITY_CACHE_MINUTES),
                    AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(2)
                });
                return false;
            }

            var bookingTime = bookingDatetime.TimeOfDay;
            var isAvailable = bookingTime >= availabilitySchedule.StartTime &&
                             bookingTime < availabilitySchedule.EndTime;

            _cache.Set(cacheKey, isAvailable, new MemoryCacheEntryOptions
            {
                Size = 1,
                SlidingExpiration = TimeSpan.FromMinutes(AVAILABILITY_CACHE_MINUTES),
                AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(2)
            });

            return isAvailable;
        }

        /// <summary>
        /// Determines if booking can be cancelled based on business rules
        /// Must be pending/confirmed and at least 24 hours in advance
        /// </summary>
        public async Task<bool> CanCancelBookingAsync(string bookingId)
        {
            var booking = await _bookingRepository.GetByIdAsync(bookingId);

            if (booking == null)
                return false;

            // Must be pending or confirmed
            var isValidStatus = booking.Status == BookingStatus.Pending ||
                               booking.Status == BookingStatus.Confirmed;

            // Must be in the future
            var isFuture = booking.BookingDatetime > DateTime.UtcNow;

            // Must be at least 24 hours in advance
            var hoursUntilBooking = (booking.BookingDatetime - DateTime.UtcNow).TotalHours;
            var isWithinCancellationWindow = hoursUntilBooking >= MIN_CANCELLATION_HOURS;

            return isValidStatus && isFuture && isWithinCancellationWindow;
        }

        /// <summary>
        /// Determines if booking can be rescheduled
        /// Same rules as cancellation
        /// </summary>
        public async Task<bool> CanRescheduleBookingAsync(string bookingId)
        {
            return await CanCancelBookingAsync(bookingId);
        }

        /// <summary>
        /// Validates state transitions using state machine pattern
        /// Prevents invalid status changes
        /// </summary>
        private void ValidateStatusTransition(BookingStatus currentStatus, BookingStatus newStatus)
        {
            // Define valid state transitions (state machine)
            var validTransitions = new Dictionary<BookingStatus, BookingStatus[]>
            {
                { BookingStatus.Pending, new[] { BookingStatus.Confirmed, BookingStatus.Cancelled } },
                { BookingStatus.Confirmed, new[] { BookingStatus.Completed, BookingStatus.Cancelled } },
                { BookingStatus.Completed, Array.Empty<BookingStatus>() }, // Terminal state
                { BookingStatus.Cancelled, Array.Empty<BookingStatus>() }  // Terminal state
            };

            if (!validTransitions[currentStatus].Contains(newStatus))
            {
                throw new InvalidOperationException(
                    $"Invalid status transition: {currentStatus} → {newStatus}");
            }
        }

        #endregion

        #region Helper Methods - Caching

        /// <summary>
        /// Retrieves doctor with caching for performance
        /// </summary>
        private async Task<Doctor?> GetDoctorWithCacheAsync(string doctorId)
        {
            var cacheKey = $"Doctor_{doctorId}";

            if (_cache.TryGetValue(cacheKey, out Doctor? cachedDoctor))
            {
                return cachedDoctor;
            }

            var doctor = await _doctorRepository.GetByIdAsync(doctorId, d => d.User);

            if (doctor != null)
            {
                _cache.Set(cacheKey, doctor, new MemoryCacheEntryOptions
                {
                    Size = 1,
                    SlidingExpiration = TimeSpan.FromMinutes(DOCTOR_CACHE_MINUTES),
                    AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(2)
                });
            }

            return doctor;
        }

        /// <summary>
        /// Retrieves patient with caching for performance
        /// </summary>
        private async Task<Patient?> GetPatientWithCacheAsync(string patientId)
        {
            var cacheKey = $"Patient_{patientId}";

            if (_cache.TryGetValue(cacheKey, out Patient? cachedPatient))
            {
                return cachedPatient;
            }

            var patient = await _patientRepository.GetByIdAsync(patientId, p => p.User);

            if (patient != null)
            {
                _cache.Set(cacheKey, patient, new MemoryCacheEntryOptions
                {
                    Size = 1,
                    SlidingExpiration = TimeSpan.FromMinutes(PATIENT_CACHE_MINUTES),
                    AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(2)
                });
            }

            return patient;
        }

        /// <summary>
        /// Retrieves user with caching for performance
        /// </summary>
        private async Task<User?> GetUserWithCacheAsync(string userId)
        {
            var cacheKey = $"User_{userId}";

            if (_cache.TryGetValue(cacheKey, out User? cachedUser))
            {
                return cachedUser;
            }

            var user = await _userRepository.GetByIdAsync(userId);

            if (user != null)
            {
                _cache.Set(cacheKey, user, new MemoryCacheEntryOptions
                {
                    Size = 1,
                    SlidingExpiration = TimeSpan.FromMinutes(30),
                    AbsoluteExpiration = DateTimeOffset.UtcNow.AddHours(2)
                });
            }

            return user;
        }

        /// <summary>
        /// Invalidates all caches related to a booking
        /// Called after create, update, delete operations
        /// </summary>
        private void InvalidateBookingCaches(string doctorId, string patientId, string? bookingId = null)
        {
            _logger.Debug("🗑️ Invalidating booking caches");

            // Remove specific booking cache
            if (!string.IsNullOrEmpty(bookingId))
            {
                _cache.Remove($"Booking_{bookingId}");
            }

            // Remove related list caches
            _cache.Remove($"DoctorBookings_{doctorId}");
            _cache.Remove($"PatientBookings_{patientId}");

            // Remove availability cache for doctor
            var date = DateTime.UtcNow.Date;
            for (int i = 0; i < 7; i++)
            {
                _cache.Remove($"DoctorAvailability_{doctorId}_{date.AddDays(i):yyyyMMdd}");
            }

            // Statistics cache will naturally expire
        }

        #endregion

        #region Helper Methods - Data Processing

        /// <summary>
        /// Builds advanced filter expression from query parameters
        /// Supports multiple filter combinations
        /// </summary>
        private Expression<Func<Booking, bool>>? BuildAdvancedFilterExpression(BookingQueryDto query)
        {
            Expression<Func<Booking, bool>>? filter = null;

            // Filter by patient
            if (!string.IsNullOrEmpty(query.PatientId))
            {
                filter = b => b.PatientId == query.PatientId;
            }

            // Filter by doctor
            if (!string.IsNullOrEmpty(query.DoctorId))
            {
                var doctorFilter = (Expression<Func<Booking, bool>>)(b => b.DoctorId == query.DoctorId);
                filter = filter == null ? doctorFilter : CombineFilters(filter, doctorFilter);
            }

            // Filter by status
            if (!string.IsNullOrEmpty(query.Status) && Enum.TryParse<BookingStatus>(query.Status, out var status))
            {
                var statusFilter = (Expression<Func<Booking, bool>>)(b => b.Status == status);
                filter = filter == null ? statusFilter : CombineFilters(filter, statusFilter);
            }

            // Filter by date range
            if (query.FromDate.HasValue)
            {
                var fromFilter = (Expression<Func<Booking, bool>>)(b => b.BookingDatetime >= query.FromDate.Value);
                filter = filter == null ? fromFilter : CombineFilters(filter, fromFilter);
            }

            if (query.ToDate.HasValue)
            {
                var toFilter = (Expression<Func<Booking, bool>>)(b => b.BookingDatetime <= query.ToDate.Value);
                filter = filter == null ? toFilter : CombineFilters(filter, toFilter);
            }

            return filter;
        }

        /// <summary>
        /// Builds ordering expression from query parameters
        /// </summary>
        private Func<IQueryable<Booking>, IOrderedQueryable<Booking>> BuildOrderByExpression(BookingQueryDto query)
        {
            if (string.IsNullOrEmpty(query.SortBy))
            {
                return q => q.OrderByDescending(b => b.BookingDatetime);
            }

            return query.SortBy.ToLower() switch
            {
                "bookingdatetime" => q => query.SortDescending
                    ? q.OrderByDescending(b => b.BookingDatetime)
                    : q.OrderBy(b => b.BookingDatetime),
                "createdat" => q => query.SortDescending
                    ? q.OrderByDescending(b => b.CreatedAt)
                    : q.OrderBy(b => b.CreatedAt),
                "status" => q => query.SortDescending
                    ? q.OrderByDescending(b => b.Status)
                    : q.OrderBy(b => b.Status),
                "amount" => q => query.SortDescending
                    ? q.OrderByDescending(b => b.Amount)
                    : q.OrderBy(b => b.Amount),
                _ => q => q.OrderByDescending(b => b.BookingDatetime)
            };
        }

        /// <summary>
        /// Combines two filter expressions with AND logic
        /// </summary>
        private Expression<Func<T, bool>> CombineFilters<T>(
            Expression<Func<T, bool>> first,
            Expression<Func<T, bool>> second)
        {
            var parameter = Expression.Parameter(typeof(T));
            var combined = Expression.AndAlso(
                Expression.Invoke(first, parameter),
                Expression.Invoke(second, parameter));
            return Expression.Lambda<Func<T, bool>>(combined, parameter);
        }

        /// <summary>
        /// Sanitizes user input to prevent XSS and injection attacks
        /// </summary>
        private string? SanitizeInput(string? input)
        {
            if (string.IsNullOrWhiteSpace(input))
                return input;

            // Remove potentially dangerous characters
            return input.Trim()
                .Replace("<", "&lt;")
                .Replace(">", "&gt;")
                .Replace("\"", "&quot;")
                .Replace("'", "&#39;");
        }

        /// <summary>
        /// Tracks search history for analytics and recommendations
        /// Fire-and-forget pattern for performance
        /// </summary>
        private async Task TrackSearchHistoryAsync(string patientId, string? searchQuery, SearchType searchType)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchQuery))
                    return;

                var searchHistory = new SearchHistory
                {
                    PatientId = patientId,
                    SearchQuery = searchQuery,
                    SearchType = searchType,
                    CreatedAt = DateTime.UtcNow
                };

                await _searchHistoryRepository.AddAsync(searchHistory);
            }
            catch (Exception ex)
            {
                // Log but don't throw - search history is non-critical
                _logger.Warning(ex, "Failed to track search history");
            }
        }

        #endregion

        #region Mapping Methods

        /// <summary>
        /// Maps booking entity to response DTO asynchronously
        /// Ensures all navigation properties are loaded
        /// </summary>
        private async Task<BookingResponseDto> MapToResponseDto(Booking booking)
        {
            // Reload with includes if necessary
            if (booking.Patient?.User == null || booking.Doctor?.User == null)
            {
                booking = await _bookingRepository.GetByIdAsync(booking.Id,
                    b => b.Patient,
                    b => b.Patient.User,
                    b => b.Doctor,
                    b => b.Doctor.User) ?? booking;
            }

            return MapToResponseDtoSync(booking);
        }

        /// <summary>
        /// Maps booking entity to response DTO synchronously
        /// Used when navigation properties are already loaded
        /// </summary>
        private BookingResponseDto MapToResponseDtoSync(Booking booking)
        {
            return new BookingResponseDto
            {
                Id = booking.Id,
                PatientId = booking.PatientId,
                PatientName = booking.Patient?.User?.Name ?? "Unknown",
                PatientEmail = booking.Patient?.User?.Email ?? string.Empty,
                PatientMobileNumber = booking.Patient?.User?.MobileNumber,
                DoctorId = booking.DoctorId,
                DoctorName = booking.Doctor?.User?.Name ?? "Unknown",
                DoctorSpecialty = booking.Doctor?.Specialty,
                DoctorClinicAddress = booking.Doctor?.ClinicAddress,
                BookingDatetime = booking.BookingDatetime,
                Status = booking.Status.ToString(),
                PaymentStatus = booking.PaymentStatus.ToString(),
                PaymentMethod = booking.PaymentMethod.ToString(),
                TotalAmount = booking.Amount,
                CancellationReason = booking.CancellationReason,
                CreatedAt = booking.CreatedAt,
                UpdatedAt = booking.UpdatedAt
            };
        }

        /// <summary>
        /// Maps booking entity to list item DTO
        /// Optimized for list views with minimal data
        /// </summary>
        private BookingListItemDto MapToListItemDto(Booking booking)
        {
            return new BookingListItemDto
            {
                Id = booking.Id,
                PatientId = booking.PatientId,
                PatientName = booking.Patient?.User?.Name ?? "Unknown",
                DoctorId = booking.DoctorId,
                DoctorName = booking.Doctor?.User?.Name ?? "Unknown",
                DoctorSpecialty = booking.Doctor?.Specialty,
                BookingDatetime = booking.BookingDatetime,
                Status = booking.Status.ToString(),
                PaymentStatus = booking.PaymentStatus.ToString(),
                TotalAmount = booking.Amount,
                CreatedAt = booking.CreatedAt
            };
        }

        #endregion
    }
}