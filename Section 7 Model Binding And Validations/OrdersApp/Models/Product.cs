using System;
using System.ComponentModel.DataAnnotations;

namespace OrdersApp.Models;

public class Product
{
    public int ProductCode { get; set;}   
    public decimal Price { get; set;}
    public int Quantity { get; set;}

    public override string ToString()
    {
        return $"\nProductCode: {ProductCode} Price: {Price} Quantity: {Quantity}";
    }

    public decimal TotalPrice()
    {
        return Price * Quantity;
    }

}
