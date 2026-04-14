namespace Domain.Entity
{
    public class StatusRessource
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ColorHex { get; set; } = "#FFFFFF"; 
    }
}
