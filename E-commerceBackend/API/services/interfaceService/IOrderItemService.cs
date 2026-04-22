using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.DTOS.Order;
using API.DTOS.orderitemDTO;

namespace API.services.interfaceService
{
 public interface IOrderItemService
    {
        Task<(bool success, string message, OrderItemDto? data)> GetOrderItemByIdAsync(int id);
        Task<(bool success, string message, List<OrderItemDto> data)> GetOrderItemsByOrderIdAsync(int orderId);
        Task<(bool success, string message, OrderItemDto? data)> CreateOrderItemAsync(CreateOrderItemDto dto);
        Task<(bool success, string message)> UpdateOrderItemAsync(UpdateOrderItemDto dto);
        Task<(bool success, string message)> DeleteOrderItemAsync(int id);
    }
}