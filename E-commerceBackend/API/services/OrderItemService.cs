using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.DTOS.Order;
using API.DTOS.orderitemDTO;
using API.Entities.order;
using API.Repo.interfaceRepo;
using API.services.interfaceService;

namespace API.services
{
   public class OrderItemService : IOrderItemService
    {
        private readonly IOrderItemRepo _orderItemRepo;
        private readonly ILogger<OrderItemService> _logger;

        public OrderItemService(IOrderItemRepo orderItemRepo, ILogger<OrderItemService> logger)
        {
            _orderItemRepo = orderItemRepo;
            _logger = logger;
        }

        public async Task<(bool success, string message, OrderItemDto? data)> GetOrderItemByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation($"🔍 Getting order item by ID: {id}");

                var orderItem = await _orderItemRepo.GetOrderItemByIdAsync(id);

                if (orderItem == null)
                {
                    _logger.LogWarning($"❌ Order item not found: {id}");
                    return (false, "Order item not found", null);
                }

                _logger.LogInformation($"✅ Order item retrieved: {id}");
                return (true, "Order item retrieved successfully", MapToDto(orderItem));
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting order item: {ex.Message}");
                return (false, "An error occurred", null);
            }
        }

        public async Task<(bool success, string message, List<OrderItemDto> data)> GetOrderItemsByOrderIdAsync(int orderId)
        {
            try
            {
                _logger.LogInformation($"📋 Getting order items for order: {orderId}");

                var orderItems = await _orderItemRepo.GetOrderItemsByOrderIdAsync(orderId);
                var orderItemDtos = orderItems.Select(MapToDto).ToList();

                _logger.LogInformation($"✅ Retrieved {orderItemDtos.Count} order items");
                return (true, "Order items retrieved successfully", orderItemDtos);
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error getting order items: {ex.Message}");
                return (false, "An error occurred", new List<OrderItemDto>());
            }
        }

        public async Task<(bool success, string message, OrderItemDto? data)> CreateOrderItemAsync(CreateOrderItemDto dto)
        {
            try
            {
                _logger.LogInformation($"🔄 Creating order item for order: {dto.OrderId}");

                var orderItem = new OrderItem
                {
                    OrderId = dto.OrderId,
                    ProductId = dto.ProductId,
                    ProductName = dto.ProductName,
                    Price = dto.Price,
                    Quantity = dto.Quantity,
                    Subtotal = dto.Subtotal
                };

                var createdOrderItem = await _orderItemRepo.CreateOrderItemAsync(orderItem);

                _logger.LogInformation($"✅ Order item created with ID: {createdOrderItem.Id}");
                return (true, "Order item created successfully", MapToDto(createdOrderItem));
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error creating order item: {ex.Message}");
                return (false, "An error occurred", null);
            }
        }

        public async Task<(bool success, string message)> UpdateOrderItemAsync(UpdateOrderItemDto dto)
        {
            try
            {
                _logger.LogInformation($"🔄 Updating order item: {dto.Id}");

                var orderItem = await _orderItemRepo.GetOrderItemByIdAsync(dto.Id);

                if (orderItem == null)
                {
                    _logger.LogWarning($"❌ Order item not found: {dto.Id}");
                    return (false, "Order item not found");
                }

                orderItem.ProductId = dto.ProductId;
                orderItem.ProductName = dto.ProductName;
                orderItem.Price = dto.Price;
                orderItem.Quantity = dto.Quantity;
                orderItem.Subtotal = dto.Subtotal;

                await _orderItemRepo.UpdateOrderItemAsync(orderItem);

                _logger.LogInformation($"✅ Order item updated: {dto.Id}");
                return (true, "Order item updated successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error updating order item: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        public async Task<(bool success, string message)> DeleteOrderItemAsync(int id)
        {
            try
            {
                _logger.LogInformation($"🗑️ Deleting order item: {id}");

                var orderItem = await _orderItemRepo.GetOrderItemByIdAsync(id);

                if (orderItem == null)
                {
                    _logger.LogWarning($"❌ Order item not found: {id}");
                    return (false, "Order item not found");
                }

                await _orderItemRepo.DeleteOrderItemAsync(id);

                _logger.LogInformation($"✅ Order item deleted: {id}");
                return (true, "Order item deleted successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError($"❌ Error deleting order item: {ex.Message}");
                return (false, "An error occurred");
            }
        }

        private OrderItemDto MapToDto(OrderItem orderItem)
        {
            return new OrderItemDto
            {
                Id = orderItem.Id,
                ProductId = orderItem.ProductId,
                ProductName = orderItem.ProductName,
                Price = orderItem.Price,
                Quantity = orderItem.Quantity,
                Subtotal = orderItem.Subtotal
            };
        }
    }
}