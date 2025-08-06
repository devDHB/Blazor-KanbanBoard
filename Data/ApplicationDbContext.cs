using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using KanbanBoard.Data.Models;

namespace KanbanBoard.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // DbSet 定義
        public DbSet<Group> Groups { get; set; }
        public DbSet<Board> Boards { get; set; }
        public DbSet<BoardList> BoardLists { get; set; }
        public DbSet<Card> Cards { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Group 設定
            modelBuilder.Entity<Group>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).HasMaxLength(500);
            });

            // ApplicationUser - Group 関係
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                entity.HasOne(u => u.Group)
                      .WithMany(g => g.Users)
                      .HasForeignKey(u => u.GroupId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Board 設定
            modelBuilder.Entity<Board>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(1000);

                // Board - User 関係 (個人ボード)
                entity.HasOne(b => b.User)
                      .WithMany(u => u.Boards)
                      .HasForeignKey(b => b.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Board - Group 関係 (グループボード)
                entity.HasOne(b => b.Group)
                      .WithMany(g => g.Boards)
                      .HasForeignKey(b => b.GroupId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // BoardList 設定
            modelBuilder.Entity<BoardList>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(100);

                // BoardList - Board 関係
                entity.HasOne(l => l.Board)
                      .WithMany(b => b.Lists)
                      .HasForeignKey(l => l.BoardId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Position
                entity.HasIndex(e => new { e.BoardId, e.Position });
            });

            // Card 設定
            modelBuilder.Entity<Card>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Description).HasMaxLength(2000);

                // Card - BoardList 関係
                entity.HasOne(c => c.List)
                      .WithMany(l => l.Cards)
                      .HasForeignKey(c => c.ListId)
                      .OnDelete(DeleteBehavior.NoAction);

                // Card - User 関係 (担当者)
                entity.HasOne(c => c.AssignedUser)
                      .WithMany(u => u.AssignedCards)
                      .HasForeignKey(c => c.AssignedUserId)
                      .OnDelete(DeleteBehavior.SetNull);

                // Position
                entity.HasIndex(e => new { e.ListId, e.Position });
            });

            // サンプルデータ
            SeedData(modelBuilder);
        }

        private void SeedData(ModelBuilder modelBuilder)
        {
            // テストグループ
            modelBuilder.Entity<Group>().HasData(
                new Group
                {
                    Id = 1,
                    Name = "開発",
                    Description = "ウェブ開発",
                    CreatedAt = DateTime.UtcNow
                }
            );
        }
    }
}