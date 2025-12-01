using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Users;

namespace DataAccessLayer.Models
{
    public class Blog : BaseEntityWithImage
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        public string? Title { get; set; }

        [MessageRequired]
        public string? Content { get; set; }

        public BlogTypeEnum BlogType { get; set; } = BlogTypeEnum.Others;

        public DateTime PublicationDate { get; set; } = DateTime.Now;

        [MessageRequired]
        public int UserId { get; set; }

        public virtual User? User { get; set; }
    }
}
