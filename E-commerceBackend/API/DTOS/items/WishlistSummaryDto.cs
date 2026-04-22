using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS.items
{
    public class WishlistSummaryDto
    {
          public List<WishlistItemDto> Items { get; set; } = new();
        public int Count { get; set; }
    }
}