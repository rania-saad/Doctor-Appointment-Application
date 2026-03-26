using DoctorAppointment.Application.DTOs.Account;
using DoctorAppointment.Application.interfaces;
using DoctorAppointment.Domain.Enum;
using DoctorAppointment.Domain.IRepository;
using DoctorAppointment.Domain.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace DoctorAppointment.Application.Services
{
    public class AccountService : IAccountService
    {
        private readonly IConfiguration _configuration;
        private readonly UserManager<User> _userManager;
        private readonly SignInManager<User> _signInManager;
        private readonly IOtpService _otpService;
        private readonly IGenericRepository<RefreshToken> _refreshTokenRepository;
        private readonly IGenericRepository<Patient> _patientRepository;
        private readonly IGenericRepository<Doctor> _doctorRepository;
        private readonly IGenericRepository<Otp> _otpRepository;
        private readonly ILogger<AccountService> _logger;

        public AccountService(
            IConfiguration configuration,
            UserManager<User> userManager,
            SignInManager<User> signInManager,
            IGenericRepository<RefreshToken> refreshTokenRepository,
            IGenericRepository<Patient> patientRepository,
            IGenericRepository<Doctor> doctorRepository,
            IGenericRepository<Otp> otpRepository,
            ILogger<AccountService> logger,
            IOtpService otpService)
        {
            _configuration = configuration;
            _userManager = userManager;
            _signInManager = signInManager;
            _refreshTokenRepository = refreshTokenRepository;
            _patientRepository = patientRepository;
            _doctorRepository = doctorRepository;
            _otpRepository = otpRepository;
            _logger = logger;
            _otpService = otpService;
        }

        // ========================================================================
        // NEW API-STYLE METHODS
        // ========================================================================

        public async Task<ServiceResponse<RegisterResponseDto>> RegisterWithOtpAsync(RegisterDto data)
        {
            try
            {
                // Check if user already exists by phone
                var existingUserByPhone = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.MobileNumber == data.Phone);

                if (existingUserByPhone != null)
                {
                    _logger.LogWarning("Registration failed: Phone already exists - {Phone}", data.Phone);
                    return ServiceResponse<RegisterResponseDto>.Failure("User with this phone already exists");
                }

                // Check if user already exists by email
                var existingUserByEmail = await _userManager.FindByEmailAsync(data.Email);
                if (existingUserByEmail != null)
                {
                    _logger.LogWarning("Registration failed: Email already exists - {Email}", data.Email);
                    return ServiceResponse<RegisterResponseDto>.Failure("User with this email already exists");
                }

                // ========================================================================
                // CRITICAL FIX: Generate ID before creating user
                // ========================================================================
                var userId = Guid.NewGuid().ToString();

                // Create new user with pre-generated ID
                var user = new User
                {
                    Id = userId, // ✅ Set ID explicitly
                    UserName = data.Phone,
                    Email = data.Email,
                    Name = data.Name,
                    MobileNumber = data.Phone,
                    Birthdate = data.BirthOfDate,
                    UserType = UserType.Patient,
                    IsActive = false, // Not active until OTP verified
                    NotificationsEnabled = true,
                    SecurityStamp = Guid.NewGuid().ToString() // ✅ Generate security stamp
                };

                var result = await _userManager.CreateAsync(user, data.Password);
                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    _logger.LogError("Registration failed: {Errors}", errors);
                    return ServiceResponse<RegisterResponseDto>.Failure($"Failed to create account: {errors}");
                }

                // Add Patient role
                await _userManager.AddToRoleAsync(user, "Patient");

                // Create Patient entity
                await _patientRepository.AddAsync(new Patient { UserId = user.Id });

                // Generate OTP
                var otp = await GenerateAndSaveOtpAsync(user.Id, OtpType.Registration);

                // Send OTP via Twilio SMS
                var smsSent = await SendOtpViaSmsAsync(data.Phone, otp);

                if (!smsSent)
                {
                    _logger.LogWarning("OTP generated but SMS failed to send for {Phone}", data.Phone);
                    // Continue anyway - user can request resend
                }

                _logger.LogInformation("User registered successfully - {Phone}", data.Phone);

                return ServiceResponse<RegisterResponseDto>.Success(new RegisterResponseDto
                {
                    UserId = user.Id,
                    Otp = otp // Remove in production for security
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration error for {Phone}", data.Phone);
                return ServiceResponse<RegisterResponseDto>.Failure("An error occurred during registration");
            }
        }

        public async Task<ServiceResponse<UserProfileDto>> VerifyOtpAsync(VerifyOtpDto data)
        {
            try
            {
                // Find user
                var user = await _userManager.FindByIdAsync(data.UserId.ToString());
                if (user == null)
                {
                    return ServiceResponse<UserProfileDto>.Failure("User not found");
                }

                // Validate OTP
                var otps = await _otpRepository.FindAsync(o =>
                    o.UserId == data.UserId &&
                    !o.IsUsed &&
                    o.ExpiresAt > DateTime.UtcNow);

                var validOtp = otps.FirstOrDefault(o => o.OtpCode == data.Otp.ToString());

                if (validOtp == null)
                {
                    _logger.LogWarning("Invalid or expired OTP for user {UserId}", data.UserId);
                    return ServiceResponse<UserProfileDto>.Failure("Invalid or expired OTP");
                }

                // Mark OTP as used
                validOtp.IsUsed = true;
                await _otpRepository.UpdateAsync(validOtp);

                // Activate user account
                if (!user.IsActive)
                {
                    user.IsActive = true;
                    user.EmailVerifiedAt = DateTime.UtcNow;
                    await _userManager.UpdateAsync(user);
                }

                _logger.LogInformation("OTP verified successfully for user {UserId}", data.UserId);

                return ServiceResponse<UserProfileDto>.Success(MapToUserProfileDto(user));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OTP verification error for user {UserId}", data.UserId);
                return ServiceResponse<UserProfileDto>.Failure("An error occurred during OTP verification");
            }
        }

        public async Task<ServiceResponse<SendOtpResponseDto>> SendOtpAsync(SendOtpDto data)
        {
            try
            {
                // Find user
                var user = await _userManager.FindByIdAsync(data.UserId.ToString());
                if (user == null)
                {
                    return ServiceResponse<SendOtpResponseDto>.Failure("User not found");
                }

                // Verify phone matches
                if (user.MobileNumber != data.Phone)
                {
                    return ServiceResponse<SendOtpResponseDto>.Failure("Phone number does not match user account");
                }

                // Generate OTP
                var otp = await GenerateAndSaveOtpAsync(user.Id, OtpType.Login);

                // Send OTP via Twilio SMS
                var smsSent = await SendOtpViaSmsAsync(data.Phone, otp);

                if (!smsSent)
                {
                    _logger.LogWarning("Failed to send OTP SMS to {Phone}", data.Phone);
                    return ServiceResponse<SendOtpResponseDto>.Failure("Failed to send OTP. Please try again.");
                }

                _logger.LogInformation("OTP sent successfully to {Phone}", data.Phone);

                return ServiceResponse<SendOtpResponseDto>.Success(new SendOtpResponseDto
                {
                    UserId = user.Id,
                    Otp = otp, // Remove in production
                    Message = "OTP sent successfully to your phone"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Send OTP error for user {UserId}", data.UserId);
                return ServiceResponse<SendOtpResponseDto>.Failure("An error occurred while sending OTP");
            }
        }


        public async Task<ServiceResponse<LoginResponseDto>> LoginAsync(LoginDto data, string ipAddress)
        {
            try
            {
                // Find user by phone
                var user = await _userManager.Users
                    .FirstOrDefaultAsync(u => u.MobileNumber == data.Phone);

                if (user == null || !user.IsActive)
                {
                    _logger.LogWarning("Login attempt failed: User not found or inactive - {Phone}", data.Phone);
                    return ServiceResponse<LoginResponseDto>.Failure("Invalid phone or password");
                }

                // Check password
                var result = await _signInManager.CheckPasswordSignInAsync(user, data.Password, lockoutOnFailure: true);

                if (result.IsLockedOut)
                {
                    _logger.LogWarning("Login attempt failed: Account locked - {Phone}", data.Phone);
                    return ServiceResponse<LoginResponseDto>.Failure("Account is locked due to multiple failed attempts");
                }

                if (!result.Succeeded)
                {
                    _logger.LogWarning("Login attempt failed: Invalid password - {Phone}", data.Phone);
                    return ServiceResponse<LoginResponseDto>.Failure("Invalid phone or password");
                }

                // Generate JWT token
                var roles = await _userManager.GetRolesAsync(user);
                var token = GenerateJwtToken(user, roles);

                await _signInManager.SignInAsync(user, isPersistent: true);

                _logger.LogInformation("User logged in successfully - {Phone}", data.Phone);

                return ServiceResponse<LoginResponseDto>.Success(new LoginResponseDto
                {
                    Data = MapToUserProfileDto(user),
                    Token = token.Token,
                    TokenType = "Bearer"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error for {Phone}", data.Phone);
                return ServiceResponse<LoginResponseDto>.Failure("An error occurred during login");
            }
        }

        public async Task<UserProfileDto?> GetUserProfileAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId) || !long.TryParse(userId, out var id))
                return null;

            var user = await _userManager.FindByIdAsync(id.ToString());
            if (user == null)
                return null;

            return MapToUserProfileDto(user);
        }

        public async Task LogoutAsync(string userId)
        {
            try
            {
                // Revoke all active refresh tokens for this user
                var tokens = await _refreshTokenRepository.FindAsync(t =>
                    t.UserId == userId &&
                    t.RevokedAt == null);

                foreach (var token in tokens)
                {
                    token.RevokedAt = DateTime.UtcNow;
                    token.RevokedByIp = "logout";
                }

                if (tokens.Any())
                {
                    await _refreshTokenRepository.UpdateRangeAsync(tokens);
                }

                _logger.LogInformation("User logged out: {UserId}", userId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout error for user {UserId}", userId);
            }
        }

        // ========================================================================
        // OTP HELPER METHODS
        // ========================================================================

        private async Task<int> GenerateAndSaveOtpAsync(string userId, OtpType otpType)
        {
            // Generate random 4-digit OTP
            return await _otpService.GenerateOtpAsync(userId, otpType);
        }

        private async Task<bool> SendOtpViaSmsAsync(string phone, int otp)
        {
            var otpSent = await _otpService.SendOtpViaSmsAsync(phone, otp);

            if (!otpSent)
            {
                _logger.LogError("Failed to send OTP via SMS to {Phone}", phone);
                return false;
            }
            _logger.LogInformation("📱 SMS: Send OTP {Otp} to {Phone}", otp, phone);
            return true;
        }

        // ========================================================================
        // JWT TOKEN GENERATION
        // ========================================================================

        private (string Token, DateTime Expiration) GenerateJwtToken(User user, IEnumerable<string> roles)
        {
            var jwtSettings = _configuration.GetSection("JWT");
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings["Key"]!));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var claims = new List<Claim>
            {
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Email, user.Email!),
                new(ClaimTypes.Name, user.Name),
                new(ClaimTypes.MobilePhone, user.MobileNumber),
                new("UserType", user.UserType.ToString())
            };

            claims.AddRange(roles.Select(role => new Claim(ClaimTypes.Role, role)));

            var expirationMinutes = int.Parse(jwtSettings["AccessTokenExpirationMinutes"] ?? "60");
            var expiration = DateTime.UtcNow.AddMinutes(expirationMinutes);

            var token = new JwtSecurityToken(
                issuer: jwtSettings["Issuer"],
                audience: jwtSettings["Audience"],
                claims: claims,
                expires: expiration,
                signingCredentials: credentials
            );

            return (new JwtSecurityTokenHandler().WriteToken(token), expiration);
        }

        // ========================================================================
        // MAPPING METHODS
        // ========================================================================

        private UserProfileDto MapToUserProfileDto(User user)
        {
            return new UserProfileDto
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email ?? string.Empty,
                Phone = user.MobileNumber,
                EmailVerifiedAt = user.EmailVerifiedAt,
                Image = user.ProfilePhoto,
                Status = user.IsActive,
                Gender = "male", // TODO: Add gender field to User model
                BirOfDate = user.Birthdate,
                CreatedAt = DateTime.UtcNow, // TODO: Add CreatedAt to User model
                UpdatedAt = DateTime.UtcNow  // TODO: Add UpdatedAt to User model
            };
        }

        // ========================================================================
        // EXISTING METHODS (Keep for backward compatibility)
        // ========================================================================

        public async Task<AuthResponseDto?> GoogleLoginAsync(GoogleAuthDto data, string ipAddress)
        {
            // Keep existing implementation
            // ... (existing code from original AccountServices.cs)
            throw new NotImplementedException();
        }

        public async Task<AuthResponseDto?> RefreshTokenAsync(string refreshToken, string ipAddress)
        {
            try
            {
                var token = await _refreshTokenRepository.FirstOrDefaultAsync(rt => rt.Token == refreshToken);

                if (token == null || !token.IsActive)
                {
                    _logger.LogWarning("Invalid or inactive refresh token used from IP: {IP}", ipAddress);
                    throw new UnauthorizedAccessException("Invalid refresh token");
                }

                // Revoke old token
                token.RevokedAt = DateTime.UtcNow;
                token.RevokedByIp = ipAddress;
                await _refreshTokenRepository.UpdateAsync(token);

                var user = await _userManager.FindByIdAsync(token.UserId.ToString());
                if (user == null)
                {
                    throw new UnauthorizedAccessException("User not found");
                }

                var roles = await _userManager.GetRolesAsync(user);
                var newAccessToken = GenerateJwtToken(user, roles);
                var newRefreshToken = await GenerateRefreshToken(user.Id, ipAddress);

                token.ReplacedByToken = newRefreshToken.Token;
                await _refreshTokenRepository.UpdateAsync(token);

                _logger.LogInformation("Token refreshed for user {Email}", user.Email);

                return new AuthResponseDto
                {
                    Success = true,
                    AccessToken = newAccessToken.Token,
                    RefreshToken = newRefreshToken.Token,
                    AccessTokenExpiration = newAccessToken.Expiration,
                    RefreshTokenExpiration = newRefreshToken.Expiration,
                    User = MapToUserDto(user, roles),
                    Message = "Token refreshed successfully"
                };
            }
            catch (UnauthorizedAccessException)
            {
                throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token refresh error");
                throw;
            }
        }

        public async Task<bool> RevokeTokenAsync(string refreshToken, string ipAddress)
        {
            try
            {
                var token = await _refreshTokenRepository.FirstOrDefaultAsync(rt => rt.Token == refreshToken);

                if (token == null || !token.IsActive)
                    return false;

                token.RevokedAt = DateTime.UtcNow;
                token.RevokedByIp = ipAddress;
                await _refreshTokenRepository.UpdateAsync(token);

                _logger.LogInformation("Refresh token revoked for user {UserId}", token.UserId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token revoke error");
                return false;
            }
        }

        public async Task<UserDto?> GetUserByIdAsync(string id)
        {
            if (string.IsNullOrWhiteSpace(id) || !long.TryParse(id, out var userId))
                return null;

            var user = await _userManager.FindByIdAsync(userId.ToString());
            if (user == null)
                return null;

            var roles = await _userManager.GetRolesAsync(user);
            return MapToUserDto(user, roles);
        }

        private async Task<(string Token, DateTime Expiration)> GenerateRefreshToken(string userId, string ipAddress)
        {
            var randomToken = GenerateRandomToken();
            var refreshToken = new RefreshToken
            {
                UserId = userId,
                Token = randomToken,
                TokenHash = HashToken(randomToken),
                ExpiresAt = DateTime.UtcNow.AddDays(7),
                CreatedAt = DateTime.UtcNow,
                CreatedByIp = ipAddress,
            };

            await _refreshTokenRepository.AddAsync(refreshToken);
            return (refreshToken.Token, refreshToken.ExpiresAt);
        }

        private string GenerateRandomToken()
        {
            var randomBytes = new byte[64];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        private string HashToken(string token)
        {
            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(token);
            var hash = sha256.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        private UserDto MapToUserDto(User user, IEnumerable<string> roles)
        {
            return new UserDto
            {
                Id = user.Id.ToString(),
                Email = user.Email ?? string.Empty,
                Name = user.Name,
                MobileNumber = user.MobileNumber,
                ProfilePhoto = user.ProfilePhoto,
                UserType = user.UserType.ToString(),
                IsActive = user.IsActive,
                EmailConfirmed = user.EmailVerifiedAt.HasValue,
                Roles = roles.ToList()
            };
        }
    }
}