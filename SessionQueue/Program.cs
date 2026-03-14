using Azure.Messaging.ServiceBus;
using Azure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SessionQueue
{
    class Program
    {
        // Service Bus namespace and queue name
        // For Managed Identity authentication, use the fully qualified namespace
        // Format: <namespace>.servicebus.windows.net
        static string serviceBusNamespace = "[REPLACE-WITH-NAMESPACE].servicebus.windows.net";
        static string queueName = "SBLab3Queue";

        static void Main(string[] args)
        {
            MainAsync().GetAwaiter().GetResult();
        }

        static async Task MainAsync()
        {
            try
            {
                // Create a ServiceBusClient using DefaultAzureCredential (Managed Identity)
                var credential = new DefaultAzureCredential();
                var client = new ServiceBusClient(serviceBusNamespace, credential);

                // Create a sender and receiver for the queue
                var sender = client.CreateSender(queueName);
                var receiver = client.CreateReceiver(queueName);

                // Send a message to the queue with SessionId
                var message = new ServiceBusMessage("Hello World!")
                {
                    MessageId = "deadbeef-dead-beef-dead-beef00000075",
                    SessionId = "First"
                };

                Console.WriteLine("Sending message...");
                await sender.SendMessageAsync(message);

                // Wait a bit for the message to be processed
                Thread.Sleep(10000);

                // Receive the message from the queue
                Console.WriteLine("Receiving message...");
                var receivedMessage = await receiver.ReceiveMessageAsync();

                if (receivedMessage != null)
                {
                    Console.WriteLine($"Receiving message - {receivedMessage.MessageId}");
                    
                    // Complete the message (remove from queue)
                    await receiver.CompleteMessageAsync(receivedMessage);
                }
                else
                {
                    Console.WriteLine("No message received.");
                }

                // Keep the console open for a bit
                await Task.WhenAny(
                    Task.Run(() => Console.ReadKey()),
                    Task.Delay(TimeSpan.FromSeconds(30))
                );

                // Clean up resources
                await sender.CloseAsync();
                await receiver.CloseAsync();
                await client.DisposeAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
            }
        }
    }
}
