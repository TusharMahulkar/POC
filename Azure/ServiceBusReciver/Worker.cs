

using Microsoft.Azure.Amqp.Framing;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly ServiceBusReciver.ServiceBusReciverQueue reciver;
    private readonly ServiceBusReciver.ServiceBusTopics topicReciver;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;
        reciver = new ServiceBusReciver.ServiceBusReciverQueue();
        topicReciver = new ServiceBusReciver.ServiceBusTopics();
    }

    protected override async Task ExecuteAsync( CancellationToken stoppingToken)
    {
        _logger.LogInformation("Background service started");
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
               // await reciver.ReceiveMessage(stoppingToken);

                await Task.WhenAll(
                        reciver.ReceiveMessage(stoppingToken)
                    ,topicReciver.ReceiveEmailMessage()
                    ,topicReciver.ReceiveSMSMessage()
                );


                await Task.Delay(1000, stoppingToken);
            }
            catch (OperationCanceledException)
                when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error receiving message");
                await Task.Delay(5000, stoppingToken);
            }
        }
    }
}