

namespace API.Entities.tokens
{
    public class RefreshToken
    {
         public int Id { get; set; }
        public string Token { get; set; } = string.Empty;
        public DateTime Expire { get; set; }
        public bool IsRevoke { get; set; }
        public DateTime Created { get; set; }
        public int PersonId { get; set; }
        public Persons Persons { get; set; } = null!;
    }
}