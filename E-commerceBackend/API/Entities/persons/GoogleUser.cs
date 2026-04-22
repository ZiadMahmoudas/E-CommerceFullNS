using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace API.Entities.persons
{
   public class GoogleUser
    {
        public int Id { get; set; }
        public int PersonId { get; set; }
        public string GoogleId { get; set; } = string.Empty;
        public string GoogleEmail { get; set; } = string.Empty;
        public DateTime ConnectedAt { get; set; } = DateTime.UtcNow;
        
        public virtual Persons Person { get; set; } = null!;
    }
}