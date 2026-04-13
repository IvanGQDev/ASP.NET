using System;
using System.ComponentModel.DataAnnotations;

namespace OrdersApp.CustomValidators;

public class MiminumYearValidatorAttribute : ValidationAttribute
{
    public int MinimunYear { get; set; } = 2000;
    public string DefaultErrorMessage {get; set;} = "Year should not be less than {0}";

    public MiminumYearValidatorAttribute()
    {

    }

    public MiminumYearValidatorAttribute(int minimunYear)
    {
        MinimunYear = minimunYear;
    }
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value != null)
        {
            DateTime date = (DateTime)value;
            if (date.Year <= MinimunYear)
            {
                return new ValidationResult(string.Format(ErrorMessage ?? DefaultErrorMessage, MinimunYear));
            }
            else
            {
                return ValidationResult.Success;
            }
        }
        return null;
    }
}
