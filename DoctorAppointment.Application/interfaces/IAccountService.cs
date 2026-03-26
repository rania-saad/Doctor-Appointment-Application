using DoctorAppointment.Application.DTOs.Account;

namespace DoctorAppointment.Application.interfaces
{
    public interface IAccountService
    {
        // ========================================================================
        // NEW API-STYLE METHODS (Phone-based with OTP)
        // ========================================================================

        /// <summary>
        /// Register user and send OTP via SMS/WhatsApp
        /// </summary>
        Task<ServiceResponse<RegisterResponseDto>> RegisterWithOtpAsync(RegisterDto data);

        /// <summary>
        /// Verify OTP after registration or login
        /// </summary>
        Task<ServiceResponse<UserProfileDto>> VerifyOtpAsync(VerifyOtpDto data);

        /// <summary>
        /// Send or resend OTP to user
        /// </summary>
        Task<ServiceResponse<SendOtpResponseDto>> SendOtpAsync(SendOtpDto data);

        /// <summary>
        /// Login with phone and password
        /// </summary>
        Task<ServiceResponse<LoginResponseDto>> LoginAsync(LoginDto data, string ipAddress);

        /// <summary>
        /// Get user profile by ID
        /// </summary>
        Task<UserProfileDto?> GetUserProfileAsync(string userId);

        /// <summary>
        /// Logout user and revoke tokens
        /// </summary>
        Task LogoutAsync(string userId);

        // ========================================================================
        // EXISTING METHODS (Keep for backward compatibility)
        // ========================================================================

        Task<AuthResponseDto?> GoogleLoginAsync(GoogleAuthDto data, string ipAddress);
        Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken, string ipAddress);
        Task<bool> RevokeTokenAsync(string refreshToken, string ipAddress);
        Task<UserDto?> GetUserByIdAsync(string id);
    }
}