

namespace API.Entities.tokens
{
    public class PendingPasswordChange
    {

        public int Id { get; set; }
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool Confirmed { get; set; }
        public string? newPasswordHash { get; set; }
        public string? NewPasswordSalt { get; set; }
    }
}