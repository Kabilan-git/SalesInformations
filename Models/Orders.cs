using System;

namespace SalesInformation.Models;

public class Orders
{
  public Guid OrderId { get; set; }
  public Guid ProductId { get; set; }
  public Guid CustomerId { get; set; }
  public string ProductName { get; set; } = string.Empty;
  public string Category { get; set; } = string.Empty;
  public string Region { get; set; } = string.Empty;
  public DateTime DateOfSale { get; set; }
  public decimal QuantitySold { get; set; }
  public decimal UnitPrice { get; set; }
  public decimal Discount { get; set; }
  public decimal ShippingCost { get; set; }
  public string PaymentMethod { get; set; } = string.Empty;
  public string CustomerName { get; set; } = string.Empty;
  public string CustomerEmail { get; set; } = string.Empty;
  public string CustomerAddress { get; set; } = string.Empty;
}
