// API/Controllers/OrderController.cs
using API.DTOS.Order;
using API.services.interfaceService;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _logger;

        public OrderController(IOrderService orderService, ILogger<OrderController> logger)
        {
            _orderService = orderService;
            _logger = logger;
        }

        private string GetUserId() => User?.Identity?.Name ?? "guest";

        [HttpPost]
        public async Task<IActionResult> CreateOrder([FromBody] CreateOrderDto dto)
        {
            _logger.LogInformation("🛒 Creating new order");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message, data) = await _orderService.CreateOrderAsync(GetUserId(), dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { order = data, message });
        }

        [HttpGet]
        public async Task<IActionResult> GetUserOrders()
        {
            var (success, message, data) = await _orderService.GetUserOrdersAsync(GetUserId());

            if (!success)
                return BadRequest(new { message });

            return Ok(new { orders = data, message });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var (success, message, data) = await _orderService.GetOrderByIdAsync(id, GetUserId());

            if (!success)
                return BadRequest(new { message });

            return Ok(new { order = data, message });
        }

        [HttpPut("{id}/status")]
        public async Task<IActionResult> UpdateOrderStatus(int id, [FromBody] UpdateOrderStatusDto dto)
        {
            var (success, message) = await _orderService.UpdateOrderStatusAsync(id, dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [HttpPost("{id}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            var (success, message) = await _orderService.CancelOrderAsync(id, GetUserId());

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllOrders()
        {
            var (success, message, data) = await _orderService.GetAllOrdersAsync();

            if (!success)
                return BadRequest(new { message });

            return Ok(new { orders = data, message });
        }
    }
}