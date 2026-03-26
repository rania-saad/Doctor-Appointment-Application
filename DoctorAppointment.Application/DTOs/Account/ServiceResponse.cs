namespace DoctorAppointment.Application.DTOs.Account
{
    /// <summary>
    /// Internal service response wrapper
    /// </summary>
    public class ServiceResponse<T>
    {
        public bool Status { get; set; }
        public string? Message { get; set; }
        public T? Data { get; set; }

        public static ServiceResponse<T> Success(T data, string? message = null)
        {
            return new ServiceResponse<T>
            {
                Status = true,
                Message = message,
                Data = data
            };
        }

        public static ServiceResponse<T> Failure(string message)
        {
            return new ServiceResponse<T>
            {
                Status = false,
                Message = message
            };
        }
    }
}
