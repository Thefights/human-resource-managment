using DataAccessLayer.Commons.EntityAbstractions;
using DataAccessLayer.Commons.EntityAnnotations;
using DataAccessLayer.Commons.Enums;
using DataAccessLayer.Models.Bookings;
using DataAccessLayer.Models.Chats;
using DataAccessLayer.Models.Ingredients;
using DataAccessLayer.Models.UserAttendances;
using DataAccessLayer.Models.UserSalaries;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace DataAccessLayer.Models.Users
{
    [Index(nameof(Email), nameof(Phone), IsUnique = true)]
    public class User : BaseEntityWithImage
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        public string? Name { get; set; }

        [MessageRequired]
        [MessageMaxLength(255)]
        [EmailAddress(ErrorMessage = "{0} must be in corrected form")]
        public string? Email { get; set; }

        [MessageRequired]
        [IgnoreDataMember]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
        ErrorMessage = "Password must be at least 8 characters long and include at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string? Password { get; set; }

        [MessageRequired]
        [MessageStringLength(10, 11)]
        public string? Phone { get; set; }

        [MessageRequired]
        public GenderEnum Gender { get; set; } = GenderEnum.Unknown;

        [MessageRequired]
        [MessageMaxLength(255)]
        public string? Address { get; set; }

        [MessageRequired]
        public DateOnly HireDate { get; set; }

        [MessageRequired]
        public UserStatusEnum UserStatus { get; set; } = UserStatusEnum.Active;

        public int? PositionId { get; set; }

        [DeleteBehavior(DeleteBehavior.SetNull)]
        public virtual Position? Position { get; set; }
        public virtual ICollection<Attendance> Attendances { get; set; } = [];
        public virtual ICollection<Blog> Blogs { get; set; } = [];
        public virtual ICollection<Booking> Bookings { get; set; } = [];
        public virtual ICollection<Import> Imports { get; set; } = [];
        public virtual ICollection<Message> Messages { get; set; } = [];
        public virtual ICollection<Notification> Notifications { get; set; } = [];
        public virtual ICollection<Payroll> Payrolls { get; set; } = [];
        public virtual ICollection<UserConversation> UserConversations { get; set; } = [];
        public virtual ICollection<WorkSchedule> WorkSchedules { get; set; } = [];
        public virtual ICollection<OvertimeRequest> OvertimeRequests { get; set; } = [];
        public virtual ICollection<WorkScheduleTemplate> WorkScheduleTemplates { get; set; } = [];
        public virtual ICollection<WorkScheduleAssignment> WorkScheduleAssignments { get; set; } = [];

        public int GetCountUnreadNotifications()
        {
            return Notifications.Count(n => n.IsRead == false);
        }

        public ICollection<Notification> GetUnreadNotifications()
        {
            return Notifications.Where(n => n.IsRead == false).ToList();
        }

        public void MarkAllNotificationsAsRead()
        {
            foreach (var notification in Notifications)
            {
                notification.IsRead = true;
            }
        }

        public void MarkNotificationAsRead(int notificationId)
        {
            var notification = Notifications.FirstOrDefault(n => n.Id == notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
            }
        }

        public int GetCountUnreadMessagesInConversation(UserConversation userConversation)
        {
            if (userConversation.LastMessageId == null
                || userConversation.LastMessageId == 0)
            {
                return userConversation.Conversation?.Messages.Count ?? 0;
            }

            var lastMessage = userConversation.LastMessage;
            if (lastMessage == null
                || lastMessage.UserId == this.Id
                || lastMessage.CreationDate <= userConversation.LastReadAt)
            {
                return 0;
            }

            return userConversation.Conversation?.Messages
                .Count(m => m.CreationDate > userConversation.LastReadAt
                && m.UserId != this.Id) ?? 0;
        }

        public int GetCountUnreadMessages()
        {
            return UserConversations.Sum(uc => GetCountUnreadMessagesInConversation(uc));
        }
    }
}