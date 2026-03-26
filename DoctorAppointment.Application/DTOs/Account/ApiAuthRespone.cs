namespace DoctorAppointment.Application.DTOs.Account
{
    public class ApiAuthResponse<T>
    {
        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ApiAuthResponse<T> Success(string message, T data)
        {
            return new ApiAuthResponse<T>
            {
                Status = true,
                Message = message,
                Data = data
            };
        }

        public static ApiAuthResponse<T> Error(string message)
        {
            return new ApiAuthResponse<T>
            {
                Status = false,
                Message = message
            };
        }
    }
}
