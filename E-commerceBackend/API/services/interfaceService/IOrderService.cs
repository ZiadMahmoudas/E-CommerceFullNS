using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.DTOS.Order;

namespace API.services.interfaceService
{
    public interface  IOrderService
    {
        Task<(bool success, string message, OrderDto? data)> CreateOrderAsync(string userId, CreateOrderDto dto);
        Task<(bool success, string message, OrderDto? data)> GetOrderByIdAsync(int id, string userId);
        Task<(bool success, string message, List<OrderDto> data)> GetUserOrdersAsync(string userId);
        Task<(bool success, string message, List<OrderDto> data)> GetAllOrdersAsync();
        Task<(bool success, string message)> UpdateOrderStatusAsync(int id, UpdateOrderStatusDto dto);
        Task<(bool success, string message)> CancelOrderAsync(int id, string userId);
    }
}