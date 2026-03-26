using DoctorAppointment.Domain.Models;

namespace DoctorAppointment.Application.Extensions
{
    public static class OtpExtensions
    {
        /// <summary>
        /// Check if OTP is still valid (not expired and not used)
        /// </summary>
        public static bool IsValid(this Otp otp)
        {
            return !otp.IsUsed && otp.ExpiresAt > DateTime.UtcNow;
        }

        /// <summary>
        /// Get remaining time before OTP expires
        /// </summary>
        public static TimeSpan GetRemainingTime(this Otp otp)
        {
            return otp.ExpiresAt - DateTime.UtcNow;
        }

        /// <summary>
        /// Mask phone number for display (e.g., 012****7890)
        /// </summary>
        public static string MaskPhone(this string phone)
        {
            if (string.IsNullOrEmpty(phone) || phone.Length < 4)
                return phone;

            return phone.Substring(0, 3) + "****" + phone.Substring(phone.Length - 4);
        }
    }
}
