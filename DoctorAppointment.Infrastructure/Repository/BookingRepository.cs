using DoctorAppointment.Domain.IRepository;
using DoctorAppointment.Domain.Models;
using DoctorAppointment.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace DoctorAppointment.Infrastructure.Repository
{
    public class BookingRepository : GenericRepository<Booking>, IBookingRepositoy
    {
        public BookingRepository(HealthcareDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsByDateAsync(DateTime date)
        {
            return await _dbSet
            .Where(p => p.BookingDatetime.Date == date.Date)
            .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsByPatientIdAsync(string id)
        {
            return await _dbSet
            .Where(p => p.PatientId == id)
            .ToListAsync();
        }
    }
}
