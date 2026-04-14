namespace Application.DTOs.Response.Contributors
{
    public class ContributorResponse
    {
        public int UserId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Bio { get; set; } = string.Empty;
        public string AvatarUrl { get; set; } = string.Empty;
        public int TotalSales { get; set; }
        public int TotalPoints { get; set; }
        public DateTime JoinedAt { get; set; } 
    }
}
