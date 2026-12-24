using Azure.Messaging.ServiceBus;

namespace ServiceBusReciver
{
    public class ServiceBusTopics
    {
        private readonly string connectionString = "<Enter Service Bus Connection String>";
        private readonly string topicName = "<Enter Topic Name>";
        private ServiceBusReceiver receiverSMS;
        private ServiceBusReceiver receiverEmail;

        public ServiceBusTopics()
        {
            var client = new ServiceBusClient(connectionString);
            receiverEmail = client.CreateReceiver(topicName, "Email");
            receiverSMS = client.CreateReceiver(topicName, "SMS");

            Console.WriteLine("Regsiter Email Successfully.");
            Console.WriteLine("Regsiter SMS Successfully.");
        }

        public async Task ReceiveEmailMessage()
        {
            ServiceBusReceivedMessage? message = await receiverEmail.ReceiveMessageAsync(TimeSpan.FromSeconds(10));
            if (message != null)
            {
                Console.WriteLine($"Email MEssage recived {message.Body.ToString()}");
                await receiverEmail.CompleteMessageAsync(message);
            }
            else
            {
                Console.WriteLine("No Email message available.");
            }
        }

        public async Task ReceiveSMSMessage()
        {
            ServiceBusReceivedMessage? message = await receiverSMS.ReceiveMessageAsync(TimeSpan.FromSeconds(10));

            if (message != null)
            {
                Console.WriteLine($"SMS Message recived {message.Body.ToString()}");
                await receiverSMS.CompleteMessageAsync(message);
            }
            else
            {
                Console.WriteLine("No SMS message available.");
            }
        }

    }
}
 