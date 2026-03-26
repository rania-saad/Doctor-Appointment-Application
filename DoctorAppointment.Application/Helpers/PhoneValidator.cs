namespace DoctorAppointment.Application.Helpers
{
    public static class PhoneValidator
    {
        /// <summary>
        /// Validate Egyptian phone number format
        /// </summary>
        public static bool IsValidEgyptianPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return false;

            // Remove any spaces, dashes, or parentheses
            phone = phone.Replace(" ", "").Replace("-", "").Replace("(", "").Replace(")", "");

            // Egyptian format: 01[0-2,5]XXXXXXXX (11 digits)
            var regex = new System.Text.RegularExpressions.Regex(@"^01[0-2,5]{1}[0-9]{8}$");
            return regex.IsMatch(phone);
        }

        /// <summary>
        /// Format phone number to standard format
        /// </summary>
        public static string FormatPhone(string phone)
        {
            if (string.IsNullOrWhiteSpace(phone))
                return phone;

            // Remove all non-digit characters
            phone = System.Text.RegularExpressions.Regex.Replace(phone, @"\D", "");

            // Ensure it starts with 01
            if (!phone.StartsWith("01"))
                phone = "0" + phone;

            return phone;
        }

        /// <summary>
        /// Convert to international format (+20...)
        /// </summary>
        public static string ToInternationalFormat(string phone)
        {
            phone = FormatPhone(phone);

            if (phone.StartsWith("0"))
                return "+2" + phone.Substring(1);

            return "+2" + phone;
        }
    }
}
