using System;
using SalesInformation.Models;

namespace SalesInformation.Repository.Interface;

public interface IRevenueRepository
{
  Task<decimal> GetTotalRevenueAsync(DateTime fromDate, DateTime toDate);
  Task<List<ProductDetails>> GetTotalRevenueByProductAsync(DateTime fromDate, DateTime toDate);
  Task<List<CategoryDetails>> GetTotalRevenueByCategoryAsync(DateTime fromDate, DateTime toDate);
  Task<List<RegionDetails>> GetTotalRevenueByRegionAsync(DateTime fromDate, DateTime toDate);
}
