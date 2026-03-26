using DoctorAppointment.Application.interfaces;
using DoctorAppointment.Domain.Enum;
using DoctorAppointment.Domain.IRepository;
using DoctorAppointment.Domain.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;

namespace DoctorAppointment.Application.Services
{
    public class OtpService : IOtpService
    {
        private readonly IGenericRepository<Otp> _otpRepository;
        private readonly ISmsService _smsService;
        private readonly IConfiguration _configuration;
        private readonly ILogger<OtpService> _logger;

        public OtpService(
            IGenericRepository<Otp> otpRepository,
            ISmsService smsService,
            IConfiguration configuration,
            ILogger<OtpService> logger)
        {
            _otpRepository = otpRepository;
            _smsService = smsService;
            _configuration = configuration;
            _logger = logger;
        }

        /// <summary>
        /// Generate cryptographically secure OTP
        /// </summary>
        public async Task<int> GenerateOtpAsync(string userId, OtpType otpType)
        {
            // Generate secure random 4-digit OTP
            using var rng = RandomNumberGenerator.Create();
            var bytes = new byte[4];
            rng.GetBytes(bytes);
            var otpCode = Math.Abs(BitConverter.ToInt32(bytes, 0)) % 9000 + 1000;

            // Save to database
            var otp = new Otp
            {
                UserId = userId,
                OtpCode = otpCode.ToString(),
                OtpType = otpType,
                ExpiresAt = DateTime.UtcNow.AddMinutes(10),
                IsUsed = false,
                CreatedAt = DateTime.UtcNow
            };

            await _otpRepository.AddAsync(otp);

            _logger.LogInformation("OTP generated for user {UserId}: {Otp}", userId, otpCode);

            return otpCode;
        }

        /// <summary>
        /// Validate OTP and mark as used
        /// </summary>
        public async Task<bool> ValidateOtpAsync(string userId, int otp)
        {
            var otps = await _otpRepository.FindAsync(o =>
                o.UserId == userId &&
                o.OtpCode == otp.ToString() &&
                !o.IsUsed &&
                o.ExpiresAt > DateTime.UtcNow);

            var validOtp = otps.FirstOrDefault();

            if (validOtp == null)
            {
                _logger.LogWarning("Invalid OTP attempt for user {UserId}", userId);
                return false;
            }

            // Mark as used
            validOtp.IsUsed = true;
            await _otpRepository.UpdateAsync(validOtp);

            _logger.LogInformation("OTP validated successfully for user {UserId}", userId);
            return true;
        }

        /// <summary>
        /// Send OTP via SMS using Twilio
        /// </summary>
        public async Task<bool> SendOtpViaSmsAsync(string phone, int otp)
        {
            try
            {
                _logger.LogInformation("Sending OTP {Otp} to {Phone} via Twilio", otp, phone);

                var result = await _smsService.SendOtpAsync(phone, otp);

                if (result)
                {
                    _logger.LogInformation("✅ OTP sent successfully to {Phone}", phone);
                }
                else
                {
                    _logger.LogWarning("❌ Failed to send OTP to {Phone}", phone);
                }

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending OTP via SMS to {Phone}", phone);
                return false;
            }
        }

        /// <summary>
        /// Send OTP via Email (placeholder for future implementation)
        /// </summary>
        public async Task<bool> SendOtpViaEmailAsync(string email, int otp)
        {
            try
            {
                // TODO: Implement email service
                _logger.LogInformation("📧 EMAIL: Send OTP {Otp} to {Email}", otp, email);

                await Task.CompletedTask;
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send email to {Email}", email);
                return false;
            }
        }

        /// <summary>
        /// Cleanup expired OTPs (run as background job)
        /// </summary>
        public async Task CleanupExpiredOtpsAsync()
        {
            try
            {
                var expiredOtps = await _otpRepository.FindAsync(o =>
                    o.ExpiresAt < DateTime.UtcNow);

                if (expiredOtps.Any())
                {
                    await _otpRepository.DeleteRangeAsync(expiredOtps);
                    _logger.LogInformation("Cleaned up {Count} expired OTPs", expiredOtps.Count());
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error cleaning up expired OTPs");
            }
        }
    }
}