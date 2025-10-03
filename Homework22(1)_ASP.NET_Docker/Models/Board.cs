namespace Homework22_1__ASP.NET_Docker.Models
{
    public class Board
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Description { get; set; }

        public List<ListEntity> Lists { get; set; } = new();
    }
}
