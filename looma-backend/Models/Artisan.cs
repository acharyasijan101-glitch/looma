namespace LoomaBackend.Models
{
    public class Artisan
    {
        public int Id { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string HeroImage { get; set; } = string.Empty;
        public string ProfileImage { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Quote { get; set; } = string.Empty;
        public bool IsVerified { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual User User { get; set; } = null!;
        public virtual ICollection<Product> Products { get; set; } = new List<Product>();
        public virtual ICollection<ArtisanStat> Stats { get; set; } = new List<ArtisanStat>();
        public virtual ICollection<ArtisanWork> Works { get; set; } = new List<ArtisanWork>();
        public virtual ICollection<ArtisanTechnique> Techniques { get; set; } = new List<ArtisanTechnique>();
        public virtual ICollection<ArtisanCertification> Certifications { get; set; } = new List<ArtisanCertification>();
        public virtual ICollection<ArtisanFollower> Followers { get; set; } = new List<ArtisanFollower>();
    }

    public class ArtisanStat
    {
        public int Id { get; set; }
        public int ArtisanId { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string Value { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        
        public virtual Artisan Artisan { get; set; } = null!;
    }

    public class ArtisanWork
    {
        public int Id { get; set; }
        public int ArtisanId { get; set; }
        public string Image { get; set; } = string.Empty;
        public string Aspect { get; set; } = string.Empty;
        
        public virtual Artisan Artisan { get; set; } = null!;
    }

    public class ArtisanTechnique
    {
        public int Id { get; set; }
        public int ArtisanId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Image { get; set; } = string.Empty;
        
        public virtual Artisan Artisan { get; set; } = null!;
    }

    public class ArtisanCertification
    {
        public int Id { get; set; }
        public int ArtisanId { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Organization { get; set; } = string.Empty;
        
        public virtual Artisan Artisan { get; set; } = null!;
    }

    public class ArtisanFollower
    {
        public int Id { get; set; }
        public int ArtisanId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public DateTime FollowedAt { get; set; } = DateTime.UtcNow;
        
        public virtual Artisan Artisan { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }
}
