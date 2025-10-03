namespace Homework22_1__ASP.NET_Docker.Models
{
    public class Card
    {
        public int Id { get; set; }
        public int ListEntityId { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Status { get; set; }
        public int Position { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public ListEntity? ListEntity { get; set; }
    }
}
