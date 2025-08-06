using System.ComponentModel.DataAnnotations;

namespace KanbanBoard.Data.Models
{
    public class Board
    {
        public int Id { get; set; }

        [Required]
        [StringLength(200)]
        public string Title { get; set; } = string.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // 외래키 - 개인 보드용
        public string? UserId { get; set; }

        // 외래키 - 그룹 보드용  
        public int? GroupId { get; set; }

        // 관계
        public virtual ApplicationUser? User { get; set; }
        public virtual Group? Group { get; set; }
        public virtual ICollection<BoardList> Lists { get; set; } = new List<BoardList>();
    }
}