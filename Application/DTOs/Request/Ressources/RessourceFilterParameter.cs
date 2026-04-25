using Application.DTOs.Response.Pagination;

namespace Application.DTOs.Request.Ressources
{
    public class RessourceFilterParameters : PaginationParameter
    {
        public string? SearchTerm { get; set; }
        public List<int>? SubjectIds { get; set; }
        public int? SubjectId { get; set; }
        public string? Status { get; set; }

        public decimal? MinPrice { get; set; }
        public decimal? MaxPrice { get; set; }
        public int? CategoryId { get; set; }
    }
}
