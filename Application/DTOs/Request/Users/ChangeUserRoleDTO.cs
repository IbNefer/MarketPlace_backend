namespace Application.DTOs.Request.Users
{
    public class ChangeUserRoleDTO
    {
        public int UserId { get; set; }
        public int NewRoleId { get; set; }
    }
}
