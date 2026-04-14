namespace Application.DTOs.Response.Trees
{
    public class SubcategoryTreeDTO
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<SubjectTreeDTO> Subjects { get; set; } = new();
    }
}
