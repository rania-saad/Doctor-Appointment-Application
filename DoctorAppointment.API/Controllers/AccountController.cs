using DoctorAppointment.Application.DTOs.Account;
using DoctorAppointment.Application.interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace DoctorAppointment.API.Controllers
{
    [Route("api/auth")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountController> _logger;

        public AccountController(IAccountService accountService, ILogger<AccountController> logger)
        {
            _accountService = accountService;
            _logger = logger;
        }

        // ========================================================================
        // REGISTRATION WITH OTP
        // ========================================================================

        /// <summary>
        /// Register a new user and send OTP
        /// POST /api/auth/register
        /// </summary>
        [HttpPost("register")]
        [ProducesResponseType(typeof(ApiAuthResponse<RegisterResponseDto>), StatusCodes.Status201Created)]
        [ProducesResponseType(typeof(ApiAuthResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Register([FromForm] RegisterDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "Validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _accountService.RegisterWithOtpAsync(model);

                if (!result.Status)
                {
                    return BadRequest(new ApiAuthResponse<object>
                    {
                        Status = false,
                        Message = result.Message
                    });
                }

                return StatusCode(201, new ApiAuthResponse<RegisterResponseDto>
                {
                    Status = true,
                    Message = "Account created. OTP sent to your WhatsApp.",
                    Data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Registration error for {Phone}", model.Phone);
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "An error occurred during registration"
                });
            }
        }

        // ========================================================================
        // OTP VERIFICATION
        // ========================================================================

        /// <summary>
        /// Verify OTP after registration or login
        /// POST /api/auth/otp/verify
        /// </summary>
        [HttpPost("otp/verify")]
        [ProducesResponseType(typeof(ApiAuthResponse<UserProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiAuthResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> VerifyOtp([FromForm] VerifyOtpDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "Validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _accountService.VerifyOtpAsync(model);

                if (!result.Status)
                {
                    return BadRequest(new ApiAuthResponse<object>
                    {
                        Status = false,
                        Message = result.Message
                    });
                }

                return Ok(new ApiAuthResponse<UserProfileDto>
                {
                    Status = true,
                    Message = "OTP verified successfully.",
                    Data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "OTP verification error for user {UserId}", model.UserId);
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "An error occurred during OTP verification"
                });
            }
        }

        // ========================================================================
        // SEND/RESEND OTP
        // ========================================================================

        /// <summary>
        /// Send or resend OTP to user
        /// POST /api/auth/otp/send
        /// </summary>
        [HttpPost("otp/send")]
        [ProducesResponseType(typeof(ApiAuthResponse<SendOtpResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiAuthResponse<object>), StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> SendOtp([FromForm] SendOtpDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "Validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var result = await _accountService.SendOtpAsync(model);

                if (!result.Status)
                {
                    return BadRequest(new ApiAuthResponse<object>
                    {
                        Status = false,
                        Message = result.Message
                    });
                }

                return Ok(new ApiAuthResponse<SendOtpResponseDto>
                {
                    Status = true,
                    Message = "OTP sent successfully",
                    Data = result.Data
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Send OTP error for user {UserId}", model.UserId);
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "An error occurred while sending OTP"
                });
            }
        }

        // ========================================================================
        // LOGIN
        // ========================================================================

        /// <summary>
        /// Login with phone and password
        /// POST /api/auth/login
        /// </summary>
        [HttpPost("login")]
        [ProducesResponseType(typeof(ApiAuthResponse<LoginResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiAuthResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> Login([FromForm] LoginDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "Validation failed",
                    Data = ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)
                });
            }

            try
            {
                var ipAddress = GetIpAddress();
                var result = await _accountService.LoginAsync(model, ipAddress);

                if (!result.Status)
                {
                    return Unauthorized(new ApiAuthResponse<object>
                    {
                        Status = false,
                        Message = result.Message ?? "Invalid credentials"
                    });
                }

                return Ok(new ApiAuthResponse<LoginResponseDto>
                {
                    Status = true,
                    Message = "Logged in successfully",
                    Data = result.Data
                });
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning(ex, "Login failed for {Phone}", model.Phone);
                return Unauthorized(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Login error for {Phone}", model.Phone);
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "An error occurred during login"
                });
            }
        }

        // ========================================================================
        // GOOGLE LOGIN (Keep existing implementation)
        // ========================================================================

        [HttpPost("google-login")]
        [ProducesResponseType(typeof(ApiAuthResponse<LoginResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiAuthResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GoogleLogin([FromBody] GoogleAuthDto model)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "Validation failed"
                });
            }

            try
            {
                var ipAddress = GetIpAddress();
                var result = await _accountService.GoogleLoginAsync(model, ipAddress);

                if (!result.Success)
                {
                    return Unauthorized(new ApiAuthResponse<object>
                    {
                        Status = false,
                        Message = "Google authentication failed"
                    });
                }

                return Ok(new ApiAuthResponse<LoginResponseDto>
                {
                    Status = true,
                    Message = "Logged in successfully",
                    Data = new LoginResponseDto
                    {
                        Data = new UserProfileDto
                        {
                            Id = result.User!.Id,
                            Name = result.User.Name,
                            Email = result.User.Email,
                            Phone = result.User.MobileNumber,
                            Image = result.User.ProfilePhoto,
                            Status = result.User.IsActive,
                            Gender = "male", // Get from user profile
                            EmailVerifiedAt = result.User.EmailConfirmed ? DateTime.UtcNow : null
                        },
                        Token = result.AccessToken,
                        TokenType = "Bearer"
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Google login error");
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "An error occurred during Google login"
                });
            }
        }

        // ========================================================================
        // LOGOUT
        // ========================================================================

        /// <summary>
        /// Logout current user
        /// POST /api/auth/logout
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        [ProducesResponseType(typeof(ApiAuthResponse<object>), StatusCodes.Status200OK)]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (userId != null)
                {
                    await _accountService.LogoutAsync(userId);
                }

                return Ok(new ApiAuthResponse<object>
                {
                    Status = true,
                    Message = "Logged out successfully"
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Logout error");
                return Ok(new ApiAuthResponse<object>
                {
                    Status = true,
                    Message = "Logged out successfully"
                });
            }
        }

        // ========================================================================
        // GET CURRENT USER PROFILE
        // ========================================================================

        /// <summary>
        /// Get current authenticated user profile
        /// GET /api/auth/me
        /// </summary>
        [HttpGet("me")]
        [Authorize]
        [ProducesResponseType(typeof(ApiAuthResponse<UserProfileDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiAuthResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userId = GetCurrentUserId();

                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new ApiAuthResponse<object>
                    {
                        Status = false,
                        Message = "User not authenticated"
                    });
                }

                var user = await _accountService.GetUserProfileAsync(userId);

                if (user == null)
                {
                    return NotFound(new ApiAuthResponse<object>
                    {
                        Status = false,
                        Message = "User not found"
                    });
                }

                return Ok(new ApiAuthResponse<UserProfileDto>
                {
                    Status = true,
                    Message = "User profile retrieved successfully",
                    Data = user
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Get current user error");
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "An error occurred"
                });
            }
        }

        // ========================================================================
        // TOKEN VALIDATION
        // ========================================================================

        /// <summary>
        /// Validate current token
        /// GET /api/auth/validate-token
        /// </summary>
        [HttpGet("validate-token")]
        [Authorize]
        [ProducesResponseType(typeof(ApiAuthResponse<TokenValidationDto>), StatusCodes.Status200OK)]
        public IActionResult ValidateToken()
        {
            var userId = GetCurrentUserId();
            var email = User.FindFirst(ClaimTypes.Email)?.Value;
            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

            return Ok(new ApiAuthResponse<TokenValidationDto>
            {
                Status = true,
                Message = "Token is valid",
                Data = new TokenValidationDto
                {
                    Valid = true,
                    UserId = userId,
                    Email = email,
                    Roles = roles
                }
            });
        }

        // ========================================================================
        // REFRESH TOKEN (Optional - if you want to keep JWT refresh)
        // ========================================================================

        [HttpPost("refresh-token")]
        [ProducesResponseType(typeof(ApiAuthResponse<LoginResponseDto>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(ApiAuthResponse<object>), StatusCodes.Status401Unauthorized)]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenDto? model = null)
        {
            try
            {
                var refreshToken = model?.RefreshToken ?? Request.Cookies["refreshToken"];

                if (string.IsNullOrEmpty(refreshToken))
                {
                    return Unauthorized(new ApiAuthResponse<object>
                    {
                        Status = false,
                        Message = "Refresh token is required"
                    });
                }

                var ipAddress = GetIpAddress();
                var result = await _accountService.RefreshTokenAsync(refreshToken, ipAddress);

                if (!result.Success)
                {
                    return Unauthorized(new ApiAuthResponse<object>
                    {
                        Status = false,
                        Message = "Invalid refresh token"
                    });
                }

                return Ok(new ApiAuthResponse<LoginResponseDto>
                {
                    Status = true,
                    Message = "Token refreshed successfully",
                    Data = new LoginResponseDto
                    {
                        Token = result.AccessToken,
                        TokenType = "Bearer"
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Token refresh error");
                return BadRequest(new ApiAuthResponse<object>
                {
                    Status = false,
                    Message = "An error occurred during token refresh"
                });
            }
        }

        // ========================================================================
        // HELPER METHODS
        // ========================================================================

        private string? GetCurrentUserId()
        {
            return User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        private string GetIpAddress()
        {
            if (Request.Headers.ContainsKey("X-Forwarded-For"))
                return Request.Headers["X-Forwarded-For"].ToString().Split(',')[0].Trim();

            return HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        }
    }
}