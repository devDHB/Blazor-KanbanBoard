using System.ComponentModel.DataAnnotations;

namespace KanbanBoard.Data.Models
{
    public class BoardList
    {
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public int Position { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 외래키
        public int BoardId { get; set; }

        // 관계
        public virtual Board Board { get; set; } = null!;
        public virtual ICollection<Card> Cards { get; set; } = new List<Card>();
    }
}