using Azure.Messaging.ServiceBus;
using System.Text.Json;

namespace serviceBusAPP
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var serviceBusOperations = new ServiceBusOperations();
            //await serviceBusOperations.SendMessage();

            await serviceBusOperations.ReceiveMessage();
        }

        public class ServiceBusOperations
        {
            string queueName = "<EnterQueueName>";
            string connectionString = "<Enter Service Bus Connection String>";
            private ServiceBusSender sender;
            private ServiceBusReceiver receiver;

            public ServiceBusOperations()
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


            public async Task ReceiveMessage()
            {
                try
                {
                    ServiceBusReceivedMessage message = await receiver.ReceiveMessageAsync(
                            TimeSpan.FromSeconds(10));

                    if (message != null)
                    {
                        string messageBody = message.Body.ToString();
                        Console.WriteLine($"Message ID: {message.MessageId}");
                        Console.WriteLine($"Message Body: {messageBody}");
                        await receiver.CompleteMessageAsync(message);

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
}
