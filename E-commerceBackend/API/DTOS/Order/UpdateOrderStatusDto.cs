using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;
using API.enums;

namespace API.DTOS.Order
{
    public class UpdateOrderStatusDto
    {
         [Required] public OrderStatus Status { get; set; }
        public string? TrackingNumber { get; set; }
        public string? Notes { get; set; }
    }
}