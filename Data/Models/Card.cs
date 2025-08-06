using System.ComponentModel.DataAnnotations;

namespace KanbanBoard.Data.Models
{
    public class Card
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        public int Position { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? DueDate { get; set; }

        // 외래키
        public int ListId { get; set; }
        public string? AssignedUserId { get; set; }

        // 관계
        public virtual BoardList List { get; set; } = null!;
        public virtual ApplicationUser? AssignedUser { get; set; }
    }
}