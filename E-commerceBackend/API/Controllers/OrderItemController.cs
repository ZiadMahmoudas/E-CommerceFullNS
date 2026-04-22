using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.DTOS.orderitemDTO;
using API.services.interfaceService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
 public class OrderItemController : ControllerBase
    {
        private readonly IOrderItemService _orderItemService;
        private readonly ILogger<OrderItemController> _logger;

        public OrderItemController(IOrderItemService orderItemService, ILogger<OrderItemController> logger)
        {
            _orderItemService = orderItemService;
            _logger = logger;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrderItemById(int id)
        {
            _logger.LogInformation($"🔍 Getting order item: {id}");

            var (success, message, data) = await _orderItemService.GetOrderItemByIdAsync(id);

            if (!success)
                return NotFound(new { message });

            return Ok(new { orderItem = data, message });
        }

        [HttpGet("order/{orderId}")]
        public async Task<IActionResult> GetOrderItemsByOrderId(int orderId)
        {
            _logger.LogInformation($"📋 Getting items for order: {orderId}");

            var (success, message, data) = await _orderItemService.GetOrderItemsByOrderIdAsync(orderId);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { orderItems = data, message });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> CreateOrderItem([FromBody] CreateOrderItemDto dto)
        {
            _logger.LogInformation("🔄 Creating order item");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message, data) = await _orderItemService.CreateOrderItemAsync(dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { orderItem = data, message });
        }

        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrderItem(int id, [FromBody] UpdateOrderItemDto dto)
        {
            _logger.LogInformation($"🔄 Updating order item: {id}");

            if (id != dto.Id)
                return BadRequest(new { message = "ID mismatch" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var (success, message) = await _orderItemService.UpdateOrderItemAsync(dto);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }

        [Authorize(Roles = "Admin")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrderItem(int id)
        {
            _logger.LogInformation($"🗑️ Deleting order item: {id}");

            var (success, message) = await _orderItemService.DeleteOrderItemAsync(id);

            if (!success)
                return BadRequest(new { message });

            return Ok(new { message });
        }
    }
}