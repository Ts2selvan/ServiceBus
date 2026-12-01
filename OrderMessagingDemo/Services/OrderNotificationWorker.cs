using Azure.Messaging.ServiceBus;
using OrderMessagingDemo.Models;
using System.ComponentModel;
using System.Text.Json;

namespace OrderMessagingDemo.Services
{
    public class OrderNotificationWorker:BackgroundService
    {
        private readonly ServiceBusProcessor _processor;

        public OrderNotificationWorker(
            ServiceBusClient serviceBusClient,
            IConfiguration configuration)
        {
            var topicName = configuration["ServiceBus:TopicName"]!;
            var subscriptionName = configuration["ServiceBus:SubscriptionName"]!;

            _processor = serviceBusClient.CreateProcessor(
                topicName,
                subscriptionName,
                new ServiceBusProcessorOptions
                {
                    AutoCompleteMessages = false,
                    MaxConcurrentCalls = 1
                });

            _processor.ProcessMessageAsync += ProcessMessageAsync;
            _processor.ProcessErrorAsync += ProcessErrorAsync;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            Console.WriteLine("Order Worker started. Listening for messages...");

            await _processor.StartProcessingAsync(stoppingToken);

            try
            {
                await Task.Delay(Timeout.Infinite, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                // Expected when application stops.
            }
            finally
            {
                await _processor.StopProcessingAsync();
                await _processor.DisposeAsync();
            }
        }

        private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
        {
            try
            {
                var json = args.Message.Body.ToString();

                var order = JsonSerializer.Deserialize<OrderRequest>(json);

                if (order == null)
                {
                    throw new InvalidOperationException("Invalid order message.");
                }

                Console.WriteLine("========== ORDER RECEIVED ==========");
                Console.WriteLine($"Order ID  : {order.OrderId}");
                Console.WriteLine($"Customer  : {order.CustomerName}");
                Console.WriteLine($"Product   : {order.ProductName}");
                Console.WriteLine($"Amount    : {order.Amount}");
                Console.WriteLine("Notification sent successfully!");
                Console.WriteLine("===================================");

                await args.CompleteMessageAsync(args.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Message processing error: {ex.Message}");

                await args.AbandonMessageAsync(args.Message);
            }
        }

        private Task ProcessErrorAsync(ProcessErrorEventArgs args)
        {
            Console.WriteLine($"Service Bus error: {args.Exception.Message}");
            Console.WriteLine($"Entity: {args.EntityPath}");

            return Task.CompletedTask;
        }
    }
}
