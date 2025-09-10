namespace DotNetEnvSvc
{
    public class Worker : BackgroundService
    {
        private readonly ILogger<Worker> _logger;

        public Worker(ILogger<Worker> logger)
        {
            
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (_logger.IsEnabled(LogLevel.Information))
                {
                    _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }

                var mySetting = Environment.GetEnvironmentVariable("MY_SETTING");
                _logger.LogInformation("MY_SETTING: {mySetting}", mySetting);
                await Task.Delay(1000, stoppingToken);
            }
        }
    }
}
