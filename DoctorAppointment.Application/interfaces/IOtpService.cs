using DoctorAppointment.Domain.Enum;

namespace DoctorAppointment.Application.interfaces
{
    public interface IOtpService
    {
        Task<int> GenerateOtpAsync(string userId, OtpType otpType);
        Task<bool> ValidateOtpAsync(string userId, int otp);
        Task<bool> SendOtpViaSmsAsync(string phone, int otp);
        Task<bool> SendOtpViaEmailAsync(string email, int otp);
        Task CleanupExpiredOtpsAsync();
    }
}
