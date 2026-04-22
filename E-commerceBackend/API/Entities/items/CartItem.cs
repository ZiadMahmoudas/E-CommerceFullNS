using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using API.Entities.Products;

namespace API.Entities.items
{
    public class CartItem
    {
         public int Id { get; set; }
        public string UserId { get; set; } = string.Empty; // User identifier
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
        public decimal PriceAtAdd { get; set; } // السعر وقت الإضافة
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation Properties
        public virtual Product Product { get; set; } = null!;
    }
}