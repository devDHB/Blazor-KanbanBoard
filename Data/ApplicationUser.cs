using Microsoft.AspNetCore.Identity;
using KanbanBoard.Data.Models;
using System.ComponentModel.DataAnnotations;

namespace KanbanBoard.Data
{
    public class ApplicationUser : IdentityUser
    {
        [StringLength(50)]
        public string? FirstName { get; set; }

        [StringLength(50)]
        public string? LastName { get; set; }

        public int? GroupId { get; set; }

        // ŠÖŒW
        public virtual Group? Group { get; set; }
        public virtual ICollection<Board> Boards { get; set; } = new List<Board>();
        public virtual ICollection<Card> AssignedCards { get; set; } = new List<Card>();

        public string FullName => $"{FirstName} {LastName}".Trim();
    }
}