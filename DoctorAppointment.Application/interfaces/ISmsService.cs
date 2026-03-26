namespace DoctorAppointment.Application.interfaces
{
    /// <summary>
    /// SMS service interface for sending messages
    /// </summary>
    public interface ISmsService
    {
        /// <summary>
        /// Send SMS message to a phone number
        /// </summary>
        Task<bool> SendSmsAsync(string toPhoneNumber, string message);

        /// <summary>
        /// Send OTP code via SMS
        /// </summary>
        Task<bool> SendOtpAsync(string toPhoneNumber, int otpCode);

        /// <summary>
        /// Send OTP with custom message template
        /// </summary>
        Task<bool> SendOtpAsync(string toPhoneNumber, int otpCode, string messageTemplate);
    }
}
