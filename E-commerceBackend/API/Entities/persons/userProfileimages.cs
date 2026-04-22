
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;


namespace API.Entities
{
    public class userProfileimages
    {
        public int Id { get; set; }

        public int PersonId { get; set; }

        public string ImageUrl { get; set; } = string.Empty;

        public string CloudinaryPublicId { get; set; } = string.Empty;

        public bool IsActive { get; set; } = false;

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public virtual Persons Person { get; set; } = null!;
    }
}