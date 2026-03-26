using DoctorAppointment.Application.interfaces;
using DoctorAppointment.Application.Settings;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;

namespace DoctorAppointment.Infrastructure.Services
{
    /// <summary>
    /// Twilio SMS service implementation
    /// </summary>
    public class TwilioSmsService : ISmsService
    {
        private readonly TwilioSettings _settings;
        private readonly ILogger<TwilioSmsService> _logger;

        public TwilioSmsService(
            IOptions<TwilioSettings> settings,
            ILogger<TwilioSmsService> logger)
        {
            _settings = settings.Value;
            _logger = logger;

            // Validate credentials before initializing
            if (string.IsNullOrWhiteSpace(_settings.AccountSid) ||
                string.IsNullOrWhiteSpace(_settings.AuthToken))
            {
                _logger.LogError("Twilio credentials are missing or invalid. AccountSid: {HasSid}, AuthToken: {HasToken}",
                    !string.IsNullOrWhiteSpace(_settings.AccountSid),
                    !string.IsNullOrWhiteSpace(_settings.AuthToken));
                throw new InvalidOperationException("Twilio credentials are not configured properly");
            }

            _logger.LogInformation("Initializing Twilio with AccountSid: {Sid}",
                _settings.AccountSid?.Substring(0, Math.Min(10, _settings.AccountSid.Length)) + "...");

            // Initialize Twilio client
            TwilioClient.Init(_settings.AccountSid, _settings.AuthToken);
        }

        /// <summary>
        /// Send SMS message to a phone number
        /// </summary>
        public async Task<bool> SendSmsAsync(string toPhoneNumber, string message)
        {
            try
            {
                // Validate FROM phone number is configured
                if (string.IsNullOrWhiteSpace(_settings.PhoneNumber))
                {
                    _logger.LogError("Twilio PhoneNumber (From) is not configured in appsettings.json");
                    throw new InvalidOperationException("Twilio PhoneNumber is not configured");
                }

                // Validate TO phone number format
                if (!IsValidPhoneNumber(toPhoneNumber))
                {
                    _logger.LogWarning("Invalid TO phone number format: {Phone}", toPhoneNumber);
                    return false;
                }

                // Format phone numbers
                var formattedToPhone = FormatPhoneNumber(toPhoneNumber);
                var formattedFromPhone = FormatPhoneNumber(_settings.PhoneNumber);

                _logger.LogInformation("Sending SMS FROM: {From} TO: {To}", formattedFromPhone, formattedToPhone);

                var messageResource = await MessageResource.CreateAsync(
                    body: message,
                    from: new PhoneNumber(formattedFromPhone),
                    to: new PhoneNumber(formattedToPhone)
                );

                if (messageResource.Status == MessageResource.StatusEnum.Failed ||
                    messageResource.Status == MessageResource.StatusEnum.Undelivered)
                {
                    _logger.LogError("SMS failed to send. Status: {Status}, Error: {Error}",
                        messageResource.Status, messageResource.ErrorMessage);
                    return false;
                }

                _logger.LogInformation("✅ SMS sent successfully. SID: {Sid}, Status: {Status}",
                    messageResource.Sid, messageResource.Status);

                return true;
            }
            catch (Twilio.Exceptions.ApiException ex)
            {
                _logger.LogError(ex, "❌ Twilio API error sending SMS to {Phone}. Code: {Code}, Message: {Message}",
                    toPhoneNumber, ex.Code, ex.Message);
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Unexpected error sending SMS to {Phone}", toPhoneNumber);
                return false;
            }
        }

        /// <summary>
        /// Send OTP code via SMS using default template
        /// </summary>
        public async Task<bool> SendOtpAsync(string toPhoneNumber, int otpCode)
        {
            var message = string.Format(_settings.OtpTemplate, otpCode);
            return await SendSmsAsync(toPhoneNumber, message);
        }

        /// <summary>
        /// Send OTP with custom message template
        /// </summary>
        public async Task<bool> SendOtpAsync(string toPhoneNumber, int otpCode, string messageTemplate)
        {
            var message = string.Format(messageTemplate, otpCode);
            return await SendSmsAsync(toPhoneNumber, message);
        }

        /// <summary>
        /// Validate phone number format
        /// </summary>
        private bool IsValidPhoneNumber(string phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            // Remove all non-digit characters
            var digitsOnly = new string(phoneNumber.Where(char.IsDigit).ToArray());

            // Phone should have at least 10 digits
            return digitsOnly.Length >= 10;
        }

        /// <summary>
        /// Format phone number to E.164 format (+[country code][number])
        /// For Egypt: +20XXXXXXXXXX
        /// </summary>
        private string FormatPhoneNumber(string phoneNumber)
        {
            // Remove all non-digit characters
            var digitsOnly = new string(phoneNumber.Where(char.IsDigit).ToArray());

            // If already starts with country code
            if (phoneNumber.StartsWith("+"))
                return phoneNumber;

            // For Egypt (country code 20)
            if (digitsOnly.StartsWith("20"))
            {
                return "+" + digitsOnly;
            }

            // If starts with 0, remove it and add country code
            if (digitsOnly.StartsWith("0"))
            {
                digitsOnly = digitsOnly.Substring(1);
            }

            // Add Egypt country code
            return "+20" + digitsOnly;
        }
    }
}