using DataAccessLayer.Commons.EntityAnnotations;
using System.ComponentModel.DataAnnotations;
using System.Runtime.Serialization;

namespace BusinessLogicLayer.DTOs
{
    public class LoginUserDTO
    {
        [MessageRequired]
        [MessageMaxLength(255)]
        [EmailAddress(ErrorMessage = "{0} must be in correct format")]
        public string Email { get; set; } = string.Empty;

        [MessageRequired]
        [IgnoreDataMember]
        [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^\da-zA-Z]).{8,}$",
        ErrorMessage = "Password must be at least 8 characters long and include at least one uppercase letter, one lowercase letter, one number, and one special character.")]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }
}
