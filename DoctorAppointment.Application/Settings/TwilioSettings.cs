using System.ComponentModel.DataAnnotations;

namespace DoctorAppointment.Application.Settings
{
    /// <summary>
    /// Twilio SMS configuration settings
    /// </summary>
    public class TwilioSettings
    {
        [Required(ErrorMessage = "Twilio AccountSid is required")]
        [RegularExpression(@"^AC[a-f0-9]{32}$", ErrorMessage = "AccountSid must start with 'AC' and be 34 characters")]
        public string AccountSid { get; set; } 

        [Required(ErrorMessage = "Twilio AuthToken is required")]
        [MinLength(32, ErrorMessage = "AuthToken must be at least 32 characters")]
        public string AuthToken { get; set; } 

        [Required(ErrorMessage = "Twilio PhoneNumber is required")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        public string PhoneNumber { get; set; } 
        public string OtpTemplate { get; set; } = "Your verification code is: {0}. Valid for 10 minutes.";

        /// <summary>
        /// Validate configuration
        /// </summary>
        public bool IsValid(out List<string> errors)
        {
            errors = new List<string>();

            if (string.IsNullOrWhiteSpace(AccountSid))
                errors.Add("AccountSid is missing");
            else if (!AccountSid.StartsWith("AC") || AccountSid.Length != 34)
                errors.Add("AccountSid must start with 'AC' and be 34 characters");

            if (string.IsNullOrWhiteSpace(AuthToken))
                errors.Add("AuthToken is missing");
            else if (AuthToken.Length < 32)
                errors.Add("AuthToken must be at least 32 characters");

            if (string.IsNullOrWhiteSpace(PhoneNumber))
                errors.Add("PhoneNumber is missing");

            return errors.Count == 0;
        }
    }
}