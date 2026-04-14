using System;
namespace Domain.Entity
{
    public class Subject
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public int subcategoryId { get; set; }
        public Subcategory subcategory { get; set; } = null!;
    }
};


