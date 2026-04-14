
namespace Application.DTOs.Response.Tag
{
    public class TagResponse
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;

        public int ResourcesCount { get; set; }
    }
}
