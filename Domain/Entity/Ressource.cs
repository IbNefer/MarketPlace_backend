using Domain.Entity;

namespace Domain.Entity
{
    public class Ressource
    {
        public int id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string ThumbnailUrl { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; }

        public int StatusId { get; set; }
        public StatusRessource Status { get; set; } = null!;

        public int ContributorId { get; set; }
        public Contributor Contributor { get; set; } = null!;

        public int SubjectId { get; set; }
        public Subject subject { get; set; } = null!;


        public List<Tag> Tags { get; set; } = new();

    }
};

