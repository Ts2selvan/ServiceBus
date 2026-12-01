using OrderMessagingDemo.Models;

namespace OrderMessagingDemo.Services.Interface
{
    public interface IOrderPublisher
    {
        Task PublishOrderAsync(OrderRequest order);
    }
}
