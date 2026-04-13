using System;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using OrdersApp.CustomValidators;

namespace OrdersApp.Models;

public class Order : IValidatableObject
{
    [BindNever]
    public int? OrderNo {get; set;}

    [Required(ErrorMessage = "{0} can't be empty or null")]
    [MiminumYearValidator(2005, ErrorMessage = "{0} should be after than 2005")]
    public DateTime OrderDate {get; set;}

    [Required(ErrorMessage = "{0} can't be empty or null")]
    public decimal? InvoicePrice {get;set;}

    [Required]
    [MinLength(1, ErrorMessage = "Order must have at least one product")]
    public List<Product> Products {get; set;} = new List<Product>();

    public override string ToString()
    {
        Random random = new Random();
        OrderNo = random.Next(1, 100000);
         return $"OrderNo: {OrderNo} DateTime: {OrderDate} InvoicePrice: {InvoicePrice}\n" + $"Products:{string.Join("\n", Products)}";
    }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        decimal calculatedTotal = Products.Sum(p => p.TotalPrice());
        if (InvoicePrice != calculatedTotal)
        {
            yield return new ValidationResult($"InvoicePrice is incorrect. Expected {calculatedTotal}",
            new[] {nameof(InvoicePrice)}
            );
        }
    }
}
