using Homework22_1__ASP.NET_Docker.Models;
using Microsoft.EntityFrameworkCore;

namespace Homework22_1__ASP.NET_Docker.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Board> Boards => Set<Board>();
        public DbSet<ListEntity> Lists => Set<ListEntity>();
        public DbSet<Card> Cards => Set<Card>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Board>().HasMany(b => b.Lists).WithOne(l => l.Board).HasForeignKey(l => l.BoardId).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<ListEntity>().HasMany(l => l.Cards).WithOne(c => c.ListEntity).HasForeignKey(c => c.ListEntityId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Board>().HasData(new Board { Id = 1, Title = "Demo Board", Description = "Seeded board" });
            modelBuilder.Entity<ListEntity>().HasData(
                new ListEntity { Id = 1, BoardId = 1, Title = "To Do", Position = 1 },
                new ListEntity { Id = 2, BoardId = 1, Title = "Doing", Position = 2 }
            );
            modelBuilder.Entity<Card>().HasData(
                new Card { Id = 1, ListEntityId = 1, Title = "Task A", Description = "Seed card", Status = "todo", Position = 1, UpdatedAt = DateTime.UtcNow },
                new Card { Id = 2, ListEntityId = 2, Title = "Task B", Description = "Seed card 2", Status = "doing", Position = 1, UpdatedAt = DateTime.UtcNow }
            );
        }
    }
}
