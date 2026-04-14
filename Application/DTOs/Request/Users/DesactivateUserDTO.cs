namespace Application.DTOs.Request.Users
{
    public class DesactivateUserDTO
    {
        public int Id { get; set; }
        public string NewStatus { get; set; } = string.Empty;
    }
}
