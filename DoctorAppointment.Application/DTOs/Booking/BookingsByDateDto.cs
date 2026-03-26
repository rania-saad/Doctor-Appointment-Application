namespace DoctorAppointment.Application.DTOs.Booking
{
    public class BookingsByDateDto
    {
        public DateTime Date { get; set; }
        public int Count { get; set; }
        public decimal Revenue { get; set; }

        // Computed
        public string FormattedDate => Date.ToString("yyyy-MM-dd");
        public string DayOfWeek => Date.ToString("dddd");
    }
}
