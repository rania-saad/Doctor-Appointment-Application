namespace DoctorAppointment.Application.DTOs
{
    /// <summary>
    /// Generic API response wrapper for consistent response format
    /// </summary>
    public class ApiResponse<T>
    {
        public bool Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }

        public static ApiResponse<T> Success(string message, T data)
        {
            return new ApiResponse<T>
            {
                Status = true,
                Message = message,
                Data = data
            };
        }

        public static ApiResponse<T> Error(string message)
        {
            return new ApiResponse<T>
            {
                Status = false,
                Message = message,
                Data = default
            };
        }
    }
}
