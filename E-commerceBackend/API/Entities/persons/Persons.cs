
using System.ComponentModel.DataAnnotations;
using API.Entities.tokens;
namespace API.Entities
{
    public class Persons
    {
        public int Id { get; set; }

        public string UserName { get; set; } = string.Empty;

        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        public string PasswordHash { get; set; } = string.Empty;

        public string PasswordSalt { get; set; } = string.Empty;

        public string Role { get; set; } = "User";

        public string ProfileImageUrl { get; set; } = "https://res.cloudinary.com/dsqtrbbmw/image/upload/v1760612462/user_ei8llz.jpg";
        public virtual ICollection<userProfileimages> ProfileImages { get; set; } = new List<userProfileimages>();
        public RefreshToken? RefreshToken { get; set; }

    }
}