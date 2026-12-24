using Azure.Messaging.ServiceBus;
using System.Text.Json;

namespace ServiceBusReciver
{
    public class ServiceBusReciverQueue
    {
        string queueName = "<EnterQueueName>";
        string connectionString = "<Enter Service Bus Connection String>";
        private ServiceBusSender sender;
        private ServiceBusReceiver receiver;

        public ServiceBusReciverQueue()
        {
            ServiceBusClient client = new ServiceBusClient(connectionString);
            sender = client.CreateSender(queueName);
            receiver = client.CreateReceiver(queueName);
        }

        public string PrepareMessage()
        {
            var order = new
            {
                OrderId = 101,
                CustomerId = 1001,
                ProductName = "Laptop",
                Amount = 55000,
                Status = "OrderPlaced"
            };
            return JsonSerializer.Serialize(order);
        }

        public async Task SendMessage()
        {
            string jsonMessage = PrepareMessage();
            ServiceBusMessage message = new ServiceBusMessage(jsonMessage)
            {
                MessageId = Guid.NewGuid().ToString(),
                ContentType = "application/json",
                Subject = "OrderPlaced"
            };

            try
            {
                await sender.SendMessageAsync(message);
                Console.WriteLine("Order published successfully!");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        public async Task ReceiveMessage(CancellationToken stoppingToken)
        {
            try
            {
                ServiceBusReceivedMessage message = await receiver.ReceiveMessageAsync(TimeSpan.FromSeconds(10), stoppingToken);

                if (message != null)
                {
                    string messageBody = message.Body.ToString();
                    Console.WriteLine($"Message ID: {message.MessageId}");
                    Console.WriteLine($"Message Body: {messageBody}");
                    await receiver.CompleteMessageAsync(message, stoppingToken);

                    Console.WriteLine("Message processed successfully!");
                }
                else
                {
                    Console.WriteLine("No message available.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.ToString());
            }

        }
    }
}
