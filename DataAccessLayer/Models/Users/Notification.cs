using DataAccessLayer.Commons.EntityAbstractions;
using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Models.Users
{
    public class Notification : BaseEntity
    {
        [Required]
        [MaxLength(255)]
        public string? Title { get; set; }

        [Required]
        [MaxLength(1000)]
        public string? Message { get; set; }

        public bool IsRead { get; set; } = false;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public int UserId { get; set; }

        public virtual User? User { get; set; }
    }
}