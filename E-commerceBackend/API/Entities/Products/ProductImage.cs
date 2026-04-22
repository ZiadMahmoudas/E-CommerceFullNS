using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.Products
{
    public class ProductImage
    {
         public int Id { get; set; }
        public int ProductId { get; set; }
        public string ImageUrl { get; set; } = string.Empty;
        public string CloudinaryPublicId { get; set; } = string.Empty;
        public bool IsPrimary { get; set; } = false; // الصورة الرئيسية
        public int DisplayOrder { get; set; } = 0;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        // Navigation Property
        public virtual Product Product { get; set; } = null!;
    }
}