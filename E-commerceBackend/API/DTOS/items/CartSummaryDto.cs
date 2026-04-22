using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS.items
{
    public class CartSummaryDto
    {
          public List<CartItemDto> Items { get; set; } = new();
        public decimal Subtotal { get; set; }
        public decimal ShippingCost { get; set; } = 30;
        public decimal Total { get; set; }
        public int ItemsCount { get; set; }
    }
}