using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace PaylocityQBOConnector.BackgroundServices;

// Infrastructure Layer (since it touches background scheduling)
public class DataSchedulerService : IHostedService, IDisposable
{
  private readonly ILogger<DataSchedulerService> _logger;
  private readonly IServiceScopeFactory _scopeFactory;
  private readonly TimeSpan _interval = TimeSpan.FromSeconds(3); // frequency
  private Timer? _timer;

  public DataSchedulerService(ILogger<DataSchedulerService> logger, IServiceScopeFactory scopeFactory)
  {
    _logger = logger;
    _scopeFactory = scopeFactory;
  }

  public Task StartAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("Data Scheduler Service starting...");
    Console.WriteLine("Data Scheduler Service starting...");

    // Run immediately, then on interval
    _timer = new Timer(async _ => await DoWorkAsync(), null, TimeSpan.Zero, _interval);

    return Task.CompletedTask;
  }

  private Task DoWorkAsync()
  {
    try
    {
      using var scope = _scopeFactory.CreateScope();

      // resolve your application service
      //var dataService = scope.ServiceProvider.GetRequiredService<IDataProcessingService>();

      //await dataService.ProcessDataAsync(CancellationToken.None);

      _logger.LogInformation("DataSchedulerService executed at: {time}", DateTimeOffset.Now);
      Console.WriteLine($"DataSchedulerService executed at: {DateTimeOffset.Now}");
      return Task.CompletedTask;
    }
    catch (Exception ex)
    {
      _logger.LogError(ex, "Error occurred while executing scheduled task.");
      return Task.CompletedTask;
    }
  }

  public Task StopAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("Data Scheduler Service stopping...");
    Console.WriteLine("Data Scheduler Service stopping...");
    _timer?.Change(Timeout.Infinite, 0);
    return Task.CompletedTask;
  }

  public void Dispose()
  {
    _timer?.Dispose();
  }
}
