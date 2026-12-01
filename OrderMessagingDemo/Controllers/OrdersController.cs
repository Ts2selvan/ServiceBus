using Microsoft.AspNetCore.Mvc;
using OrderMessagingDemo.Models;
using OrderMessagingDemo.Services.Interface;

namespace OrderMessagingDemo.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly IOrderPublisher _publisher;

        public OrdersController(IOrderPublisher publisher)
        {
            _publisher = publisher;
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrder(OrderRequest order)
        {
            await _publisher.PublishOrderAsync(order);

            return Accepted(new
            {
                Message = "Order accepted and sent to Azure Service Bus.",
                OrderId = order.OrderId
            });
        }
    }
}
