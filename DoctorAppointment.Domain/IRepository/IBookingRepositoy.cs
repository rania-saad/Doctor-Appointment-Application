using DoctorAppointment.Domain.Models;

namespace DoctorAppointment.Domain.IRepository
{
    public interface IBookingRepositoy : IGenericRepository<Booking>
    {
        Task<IEnumerable<Booking>> GetAllBookingsByDateAsync(DateTime date);
        Task<IEnumerable<Booking>> GetAllBookingsByPatientIdAsync(string id);
    }
}
