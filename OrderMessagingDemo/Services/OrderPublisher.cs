using Azure.Messaging.ServiceBus;
using OrderMessagingDemo.Models;
using OrderMessagingDemo.Services.Interface;
using System.Text.Json;

namespace OrderMessagingDemo.Services
{
    public class OrderPublisher : IOrderPublisher
    {

        private readonly ServiceBusSender _sender;

        public OrderPublisher(ServiceBusClient serviceBusClient, IConfiguration configuration)
        {
            var topicName = configuration["ServiceBus:TopicName"];

            _sender = serviceBusClient.CreateSender(topicName);
        }

        public async Task PublishOrderAsync(OrderRequest order)
        {
            var json = JsonSerializer.Serialize(order);

            var message = new ServiceBusMessage(json)
            {
                MessageId = Guid.NewGuid().ToString(),
                Subject = "OrderCreated"
            };

            message.ApplicationProperties["EventType"] = "OrderCreated";

            await _sender.SendMessageAsync(message);

            Console.WriteLine($"Order {order.OrderId} published to Service Bus.");
        }
    }
}
