using Domain.Entity;

namespace Domain.Entity
{
    public class Subcategory
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public Category category { get; set; } = null!;

        public virtual ICollection<Subject> Subjects { get; set; } = new List<Subject>();
    }
};


