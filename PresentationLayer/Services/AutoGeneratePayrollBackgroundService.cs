using BusinessLogicLayer.Interfaces.Services;

namespace PresentationLayer.Services
{
    public class AutoGeneratePayrollBackgroundService(IServiceProvider serviceProvider) : IHostedService, IDisposable
    {
        private Timer? _timer = null;
        private readonly IServiceProvider _serviceProvider = serviceProvider;

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _timer = new Timer(ExecuteAsync, null, TimeSpan.Zero, TimeSpan.FromDays(1));
            return Task.CompletedTask;
        }

        private async void ExecuteAsync(object? state)
        {
            using var scope = _serviceProvider.CreateScope();

            var payrollService = scope.ServiceProvider.GetRequiredService<IPayRollService>();
            await payrollService.AutoGeneratePayroll();
        }

        public Task StopAsync(CancellationToken cancellationToken)
        {
            _timer?.Change(Timeout.Infinite, 0);
            return Task.CompletedTask;
        }

        public void Dispose()
        {
            _timer?.Dispose();
        }
    }
}