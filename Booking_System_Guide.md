# 🏥 Doctor Appointment Booking System - Updated API Guide

## 📋 Overview

This guide covers the updated booking system API that matches the JSON response format from your Postman collection.

---

## 🔄 API Changes Summary

### Key Updates

1. **Changed Route**: `api/[controller]` → `api/appointments`
2. **Response Format**: Wrapped in `ApiResponse<T>` with `status`, `message`, `data`
3. **Request Format**: Using `[FromForm]` for POST requests
4. **Date/Time Format**: Accepts flexible formats like `"2025-12-8"` and `"14:00"`
5. **Status Format**: Uses snake_case (e.g., `"pending_payment"`)

---

## 🌐 API Endpoints

### 1. Book Appointment

**Endpoint**: `POST /api/appointments/book`

**Authentication**: Bearer Token Required

**Request Format**: Form Data

**Request Body**:

```
doctor_id: 1
date: 2025-12-8
time: 14:00
```

**C# DTO**:

```csharp
public class BookAppointmentDto
{
    [Required(ErrorMessage = "Doctor ID is required")]
    public long DoctorId { get; set; }

    [Required(ErrorMessage = "Date is required")]
    [RegularExpression(@"^\d{4}-\d{1,2}-\d{1,2}$")]
    public string Date { get; set; }

    [Required(ErrorMessage = "Time is required")]
    [RegularExpression(@"^\d{1,2}:\d{2}$")]
    public string Time { get; set; }
}
```

**Success Response** (201 Created):

```json
{
  "status": true,
  "message": "Appointment booked successfully",
  "data": {
    "id": 1,
    "doctor_id": 1,
    "user_id": 101,
    "appointment_date": "2025-12-8",
    "appointment_time": "14:00",
    "price": 430,
    "status": "pending_payment",
    "created_at": "2025-12-08T16:23:50.000000Z",
    "updated_at": "2025-12-08T16:23:50.000000Z",
    "doctor": "Dr. John Smith",
    "patient": "John Doe"
  }
}
```

**Error Response** (400 Bad Request):

```json
{
  "status": false,
  "message": "Doctor is not available at the selected time"
}
```

**Business Rules**:

- ✅ Must be at least 1 hour in advance
- ✅ Cannot book more than 90 days ahead
- ✅ Must be during business hours (8 AM - 8 PM)
- ✅ Time slots must be on the hour or half hour (e.g., 14:00, 14:30)
- ✅ Doctor must be available at selected time
- ✅ Time slot must not be already booked

---

### 2. Get My Bookings

**Endpoint**: `GET /api/appointments/my-bookings`

**Authentication**: Bearer Token Required

**Success Response** (200 OK):

```json
{
  "status": true,
  "message": "My bookings retrieved successfully",
  "data": [
    {
      "id": 1,
      "doctor": {
        "id": 1,
        "name": "Dr. John Smith",
        "image": "https://example.com/image.jpg",
        "spec": "Cardiology",
        "address": "123 Medical St"
      },
      "date": "2025-12-08",
      "time": "14:00:00",
      "status": "pending_payment",
      "can_reschedule": true,
      "can_cancel": true
    }
  ]
}
```

**Features**:

- Returns all bookings for the authenticated user
- Includes doctor information
- Shows whether booking can be rescheduled or cancelled
- Sorted by booking datetime

---

### 3. Cancel Appointment

**Endpoint**: `POST /api/appointments/{id}/cancel`

**Authentication**: Bearer Token Required

**Path Parameter**: `id` (booking ID)

**Success Response** (200 OK):

```json
{
  "status": true,
  "message": "Appointment cancelled successfully"
}
```

**Error Response** (400 Bad Request):

```json
{
  "status": false,
  "message": "Bookings must be cancelled at least 24 hours in advance"
}
```

**Business Rules**:

- ✅ Must be at least 24 hours before appointment
- ✅ Only pending or confirmed bookings can be cancelled
- ✅ User must own the booking or be an admin

---

### 4. Reschedule Appointment

**Endpoint**: `POST /api/appointments/{id}/reschedule`

**Authentication**: Bearer Token Required

**Path Parameter**: `id` (booking ID)

**Request Format**: Form Data

**Request Body**:

```
appointment_date: 2025-12-9
appointment_time: 10:00
```

**C# DTO**:

```csharp
public class RescheduleAppointmentDto
{
    [Required]
    [RegularExpression(@"^\d{4}-\d{1,2}-\d{1,2}$")]
    public string AppointmentDate { get; set; }

    [Required]
    [RegularExpression(@"^\d{1,2}:\d{2}$")]
    public string AppointmentTime { get; set; }
}
```

**Success Response** (200 OK):

```json
{
  "status": true,
  "message": "Appointment rescheduled successfully",
  "data": {
    "id": 4,
    "doctor_id": 1,
    "user_id": 101,
    "appointment_date": "2025-12-9",
    "appointment_time": "10:00",
    "price": 767,
    "status": "pending_payment",
    "created_at": "2025-12-08T19:08:00.000000Z",
    "updated_at": "2025-12-08T19:08:42.000000Z",
    "doctor": "Dr. Jane Doe",
    "patient": "John Doe"
  }
}
```

**Business Rules**:

- ✅ Same rules as cancellation (24 hours notice)
- ✅ New time slot must be available
- ✅ Doctor must be available at new time
- ✅ All booking validation rules apply to new datetime

---

## 🔧 Implementation Steps

### Step 1: Update Controller Route

**Before**:

```csharp
[Route("api/[controller]")]
public class BookingsController : ControllerBase
```

**After**:

```csharp
[Route("api/appointments")]
public class BookingsController : ControllerBase
```

### Step 2: Add Response Wrapper

Create a generic API response class:

```csharp
public class ApiResponse<T>
{
    public bool Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }

    public static ApiResponse<T> Success(string message, T data)
    {
        return new ApiResponse<T>
        {
            Status = true,
            Message = message,
            Data = data
        };
    }

    public static ApiResponse<T> Error(string message)
    {
        return new ApiResponse<T>
        {
            Status = false,
            Message = message
        };
    }
}
```

### Step 3: Update Controller Actions

Wrap all responses in `ApiResponse<T>`:

```csharp
// Success Example
return Ok(new ApiResponse<BookingResponseDto>
{
    Status = true,
    Message = "Appointment booked successfully",
    Data = booking
});

// Error Example
return BadRequest(new ApiResponse<object>
{
    Status = false,
    Message = "Invalid input"
});
```

### Step 4: Add Form Data Support

Use `[FromForm]` attribute for POST requests:

```csharp
[HttpPost("book")]
public async Task<IActionResult> BookAppointment([FromForm] BookAppointmentDto dto)
{
    // Implementation
}
```

### Step 5: Handle Date/Time Parsing

Create validation method in DTO:

```csharp
public void Validate()
{
    if (!DateTime.TryParse(Date, out var parsedDate))
    {
        throw new ValidationException("Invalid date format");
    }

    if (!TimeSpan.TryParse(Time, out var parsedTime))
    {
        throw new ValidationException("Invalid time format");
    }
}
```

---

## ✅ Validation Rules

### Date Validation

- Format: `YYYY-M-D` or `YYYY-MM-DD` (e.g., `2025-12-8` or `2025-12-08`)
- Must be in the future
- Must be within 90 days from now

### Time Validation

- Format: `HH:MM` (e.g., `14:00`)
- Must be between 08:00 and 20:00 (8 AM - 8 PM)
- Must be on the hour or half hour (e.g., 14:00, 14:30)

### Example Valid Inputs

✅ `date: 2025-12-8, time: 14:00`
✅ `date: 2025-12-25, time: 09:30`
✅ `date: 2025-1-5, time: 18:00`

### Example Invalid Inputs

❌ `date: 2025-12-08, time: 14:15` (not on hour/half hour)
❌ `date: 2025-12-8, time: 21:00` (outside business hours)
❌ `date: 12-8-2025, time: 14:00` (wrong date format)

---

## 🔒 Security Implementation

### 1. Authentication

All endpoints require JWT bearer token:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

### 2. Authorization Rules

| Endpoint              | Patient  | Doctor   | Admin |
| --------------------- | -------- | -------- | ----- |
| POST /book            | ✅ (own) | ❌       | ✅    |
| GET /my-bookings      | ✅ (own) | ✅ (own) | ✅    |
| POST /{id}/cancel     | ✅ (own) | ✅ (own) | ✅    |
| POST /{id}/reschedule | ✅ (own) | ✅ (own) | ✅    |

### 3. Input Sanitization

All user inputs are sanitized to prevent XSS:

```csharp
private string? SanitizeInput(string? input)
{
    return input?.Trim()
        .Replace("<", "&lt;")
        .Replace(">", "&gt;")
        .Replace("\"", "&quot;")
        .Replace("'", "&#39;");
}
```

---

## 📊 Status Mapping

### Database → API Response

| Database Status | API Status        |
| --------------- | ----------------- |
| `Pending`       | `pending_payment` |
| `Confirmed`     | `confirmed`       |
| `Completed`     | `completed`       |
| `Cancelled`     | `cancelled`       |

### Implementation

```csharp
public string GetApiStatus(BookingStatus dbStatus)
{
    return dbStatus switch
    {
        BookingStatus.Pending => "pending_payment",
        BookingStatus.Confirmed => "confirmed",
        BookingStatus.Completed => "completed",
        BookingStatus.Cancelled => "cancelled",
        _ => dbStatus.ToString().ToLower()
    };
}
```

---

## 🧪 Testing with Postman

### 1. Set Environment Variables

```
url: https://your-api-domain.com/api/
token: {{your-jwt-token}}
```

### 2. Book Appointment Test

```http
POST {{url}}appointments/book
Authorization: Bearer {{token}}
Content-Type: multipart/form-data

doctor_id: 1
date: 2025-12-25
time: 14:00
```

### 3. Get My Bookings Test

```http
GET {{url}}appointments/my-bookings
Authorization: Bearer {{token}}
```

### 4. Cancel Appointment Test

```http
POST {{url}}appointments/1/cancel
Authorization: Bearer {{token}}
```

### 5. Reschedule Appointment Test

```http
POST {{url}}appointments/1/reschedule
Authorization: Bearer {{token}}
Content-Type: multipart/form-data

appointment_date: 2025-12-26
appointment_time: 10:00
```

---

## 🐛 Common Issues & Solutions

### Issue 1: 400 Bad Request - Invalid Date Format

**Problem**: Date format doesn't match expected pattern

**Solution**: Use format `YYYY-M-D` (e.g., `2025-12-8`)

```
✅ 2025-12-8
✅ 2025-12-08
❌ 12/8/2025
❌ 08-12-2025
```

### Issue 2: 400 Bad Request - Time Slot Not Available

**Problem**: Doctor already has booking at that time

**Solution**: Check doctor availability first

```csharp
GET /api/appointments/check-availability?doctorId=1&bookingDatetime=2025-12-08T14:00:00
```

### Issue 3: 401 Unauthorized

**Problem**: Missing or invalid JWT token

**Solution**: Include valid bearer token in header

```http
Authorization: Bearer YOUR_VALID_TOKEN_HERE
```

### Issue 4: 403 Forbidden

**Problem**: User doesn't have permission to access/modify booking

**Solution**: Ensure user owns the booking or is an admin

### Issue 5: Time Slot Validation Error

**Problem**: Trying to book at 14:15 (not on hour/half hour)

**Solution**: Use only `:00` or `:30` minutes

```
✅ 14:00, 14:30
❌ 14:15, 14:45
```

---

## 🚀 Performance Optimizations

### 1. Caching Strategy

```csharp
// Cache doctor availability for 10 minutes
var cacheKey = $"DoctorAvailability_{doctorId}_{date:yyyyMMdd}";
if (_cache.TryGetValue(cacheKey, out bool isAvailable))
{
    return isAvailable;
}
```

### 2. Eager Loading

```csharp
// Load all related data in single query
var booking = await _bookingRepository.GetByIdAsync(id,
    b => b.Patient,
    b => b.Patient.User,
    b => b.Doctor,
    b => b.Doctor.User);
```

### 3. Query Optimization

```csharp
// Use efficient indexes
[Index(nameof(DoctorId), nameof(BookingDatetime))]
[Index(nameof(PatientId), nameof(Status))]
```

---

## 📈 Monitoring & Logging

### Log Examples

```csharp
// Successful booking
_logger.Information("✅ Appointment booked: {BookingId} for Patient {PatientId} with Doctor {DoctorId}",
    booking.Id, patientId, doctorId);

// Cancellation
_logger.Information("❌ Appointment cancelled: {BookingId} by User {UserId}",
    id, userId);

// Validation error
_logger.Warning("⚠️ Invalid booking attempt: {Reason}",
    "Time slot not available");
```

### Health Check

Add health check endpoint:

```csharp
[HttpGet("health")]
[AllowAnonymous]
public IActionResult Health()
{
    return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
}
```

---

## 📚 Additional Resources

### API Documentation

- Use Swagger/OpenAPI for interactive documentation
- Document all validation rules
- Include example requests and responses

### Code Examples

```bash
# Generate Swagger docs
dotnet add package Swashbuckle.AspNetCore
```

### Database Migrations

```bash
# Create new migration for changes
dotnet ef migrations add UpdateBookingApiFormat

# Apply migration
dotnet ef database update
```

---

## 🎯 Production Checklist

- [ ] Update API routes to `/api/appointments`
- [ ] Wrap all responses in `ApiResponse<T>`
- [ ] Add `[FromForm]` for POST requests
- [ ] Implement date/time validation
- [ ] Add status format conversion (snake_case)
- [ ] Test all endpoints with Postman
- [ ] Update API documentation
- [ ] Configure CORS for production domains
- [ ] Set up rate limiting
- [ ] Enable request/response logging
- [ ] Add health check endpoint
- [ ] Configure SSL certificates
- [ ] Set up monitoring and alerts

---

## 💡 Best Practices

1. **Always validate user input** before processing
2. **Use caching** for frequently accessed data
3. **Log all operations** for debugging and monitoring
4. **Return consistent response format** using `ApiResponse<T>`
5. **Include meaningful error messages** in responses
6. **Use async/await** for all database operations
7. **Implement proper authorization** checks
8. **Sanitize user input** to prevent XSS
9. **Use parameterized queries** to prevent SQL injection
10. **Test edge cases** like timezone handling, concurrent bookings

---

## 📞 Support

For issues or questions:

- Check logs in `/logs` directory
- Review Swagger documentation at `/swagger`
- Test endpoints with Postman collection
- Monitor API health at `/api/appointments/health`

---

## 🔄 Version History

- **v2.0** (Current): Updated to match JSON API format
  - Changed routes to `/api/appointments`
  - Added `ApiResponse<T>` wrapper
  - Support for form data requests
  - Flexible date/time formats
- **v1.0**: Initial implementation
  - Basic CRUD operations
  - RESTful endpoints

---
