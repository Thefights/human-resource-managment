using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Commons.EntityAnnotations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class MessageStringLengthAttribute : LengthAttribute
    {
        private readonly int _fixedLength;
        private readonly int _minimumLength;
        private readonly int _maximumLength;

        private readonly string _stringLengthCase;

        public MessageStringLengthAttribute(int length) : base(length, length)
        {
            _fixedLength = length;
            _stringLengthCase = "Fixed";
            ErrorMessage = "{0} must be exactly at {1} characters";
        }

        public MessageStringLengthAttribute(int minLength, int maxLength) : base(minLength, maxLength)
        {
            _minimumLength = minLength;
            _maximumLength = maxLength;
            _stringLengthCase = "Range";
            ErrorMessage = "{0} must be between {1} and {2} characters long";
        }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            switch (_stringLengthCase)
            {
                case "Fixed":
                    if (value is string str1 && str1.Length != _fixedLength)
                    {
                        return new ValidationResult(string.Format(ErrorMessageString, validationContext.DisplayName, _fixedLength));
                    }
                    break;
                case "Range":
                    if (value is string str2 && (str2.Length < _minimumLength || str2.Length > _maximumLength))
                    {
                        return new ValidationResult(string.Format(ErrorMessageString, validationContext.DisplayName, _minimumLength, _maximumLength));
                    }
                    break;
                default:
                    break;
            }
            return ValidationResult.Success;
        }
    }
}
