using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MDM.BVCR.Services.Background.Jobs;

public class QueuedProcessorBackgroundService(
    IBackgroundTaskQueue taskQueue,
    IServiceProvider serviceProvider,
    ILoggerFactory loggerFactory)
    : BackgroundService
{
    private readonly ILogger _logger = loggerFactory.CreateLogger<QueuedProcessorBackgroundService>();

    protected override async Task ExecuteAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Queued Processor Background Service is starting.");

        while (!cancellationToken.IsCancellationRequested)
        {
            var workItem = await taskQueue.DequeueAsync(cancellationToken);

            try
            {
                await workItem(serviceProvider, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error occurred executing {nameof(workItem)}.");
            }
        }

        _logger.LogInformation("Queued Processor Background Service is stopping.");
    }
}