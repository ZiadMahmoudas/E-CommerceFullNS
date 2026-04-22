using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace API.DTOS
{
    public class GoogleLoginDto
    {
         [Required]
        public string GoogleToken { get; set; } = string.Empty;
    }
}