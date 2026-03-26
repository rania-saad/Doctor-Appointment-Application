namespace DoctorAppointment.Application.DTOs.Booking
{
    public class BookingStatisticsDto
    {
        // Counts
        public int TotalBookings { get; set; }
        public int PendingBookings { get; set; }
        public int ConfirmedBookings { get; set; }
        public int CompletedBookings { get; set; }
        public int CancelledBookings { get; set; }

        // Revenue
        public decimal TotalRevenue { get; set; }
        public decimal PendingRevenue { get; set; }

        // Trends
        public List<BookingsByDateDto> BookingsByDate { get; set; } = new();

        // Computed Metrics
        public decimal AverageBookingValue => TotalBookings > 0 ? TotalRevenue / TotalBookings : 0;
        public decimal CancellationRate => TotalBookings > 0 ? (decimal)CancelledBookings / TotalBookings * 100 : 0;
        public decimal CompletionRate => TotalBookings > 0 ? (decimal)CompletedBookings / TotalBookings * 100 : 0;
    }
}
