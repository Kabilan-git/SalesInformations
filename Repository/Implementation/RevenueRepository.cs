using System;
using Microsoft.EntityFrameworkCore;
using SalesInformation.Data;
using SalesInformation.Models;
using SalesInformation.Repository.Interface;

namespace SalesInformation.Repository.Implementation;

public class RevenueRepository(AppDbContext context) : IRevenueRepository
{
  public async Task<decimal> GetTotalRevenueAsync(DateTime fromDate, DateTime toDate)
  {
    try
    {
      decimal getTotalRevenue = context.Orders
      .Where(x => x.DateOfSale >= fromDate && x.DateOfSale <= toDate).Sum(x => x.ShippingCost);
      return getTotalRevenue;
    }
    catch (System.Exception)
    {
      throw;
    }
  }

  public async Task<List<ProductDetails>> GetTotalRevenueByProductAsync(DateTime fromDate, DateTime toDate)
  {
    try
    {
      List<ProductDetails> getTotalRevenueByProduct = await context.Orders
      .Where(x => x.DateOfSale >= fromDate && x.DateOfSale <= toDate)
      .GroupBy(x => x.ProductName)
      .Select(y => new ProductDetails
      {
        ProductName = y.Key,
        TotalRevenue = y.Sum(x => x.ShippingCost)
      }).ToListAsync();
      return getTotalRevenueByProduct;
    }
    catch (System.Exception)
    {
      throw;
    }
  }
  public async Task<List<CategoryDetails>> GetTotalRevenueByCategoryAsync(DateTime fromDate, DateTime toDate)
  {
    try
    {
      List<CategoryDetails> getTotalRevenueByCategory = await context.Orders
      .Where(x => x.DateOfSale >= fromDate && x.DateOfSale <= toDate)
      .GroupBy(x => x.Category)
      .Select(y => new CategoryDetails
      {
        Category = y.Key,
        TotalRevenue = y.Sum(x => x.ShippingCost)
      }).ToListAsync();
      return getTotalRevenueByCategory;
    }
    catch (System.Exception)
    {

      throw;
    }
  }
  public async Task<List<RegionDetails>> GetTotalRevenueByRegionAsync(DateTime fromDate, DateTime toDate)
  {
    try
    {
      List<RegionDetails> getTotalRevenueByProduct = await context.Orders
      .Where(x => x.DateOfSale >= fromDate && x.DateOfSale <= toDate)
      .GroupBy(x => x.Region)
      .Select(y => new RegionDetails
      {
        Region = y.Key,
        TotalRevenue = y.Sum(x => x.ShippingCost)
      }).ToListAsync();
      return getTotalRevenueByProduct;
    }
    catch (System.Exception)
    {
      throw;
    }
  }
}
