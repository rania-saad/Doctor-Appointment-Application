using DoctorAppointment.Application.interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DoctorAppointment.Infrastructure.Jobs
{
    /// <summary>
    /// Background service to cleanup expired OTPs
    /// </summary>
    public class OtpCleanupService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OtpCleanupService> _logger;
        private readonly TimeSpan _interval = TimeSpan.FromHours(1);

        public OtpCleanupService(
            IServiceProvider serviceProvider,
            ILogger<OtpCleanupService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("OTP Cleanup Service started");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await CleanupExpiredOtpsAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in OTP cleanup service");
                }

                await Task.Delay(_interval, stoppingToken);
            }

            _logger.LogInformation("OTP Cleanup Service stopped");
        }

        private async Task CleanupExpiredOtpsAsync()
        {
            using var scope = _serviceProvider.CreateScope();
            var otpService = scope.ServiceProvider.GetRequiredService<IOtpService>();

            await otpService.CleanupExpiredOtpsAsync();
        }
    }
}
