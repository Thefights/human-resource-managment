using System.ComponentModel.DataAnnotations;

namespace DataAccessLayer.Commons.EntityAnnotations
{
    [AttributeUsage(AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = false)]
    public class NumberMustBeEqualOrGreaterThan(double _fixedNumber) : ValidationAttribute("{0} must be equal or greater than {1}")
    {
        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            if (value is double number && number < _fixedNumber)
            {
                return new ValidationResult(FormatErrorMessage(validationContext.DisplayName));
            }
            return ValidationResult.Success;
        }

        public override string FormatErrorMessage(string name)
        {
            return string.Format(ErrorMessageString, name, _fixedNumber);
        }
    }
}
