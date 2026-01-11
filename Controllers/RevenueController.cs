using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using SalesInformation.Models;
using SalesInformation.Repository.Interface;

namespace SalesInformation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RevenueController(IRevenueRepository revenueRepository) : ControllerBase
    {
        [HttpGet("GetTotalRevenue")]
        public async Task<IActionResult> GetTotalRevenueAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                decimal getTotalRevenue = await revenueRepository.GetTotalRevenueAsync(fromDate, toDate);
                return getTotalRevenue > 0 ? Ok(getTotalRevenue) : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("GetTotalRevenueByProduct")]
        public async Task<IActionResult> GetTotalRevenueByProductAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                List<ProductDetails> getTotalRevenue = await revenueRepository.GetTotalRevenueByProductAsync(fromDate, toDate);
                return getTotalRevenue != null ? Ok(getTotalRevenue) : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }
        [HttpGet("GetTotalRevenueByCategory")]
        public async Task<IActionResult> GetTotalRevenueByCategoryAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                List<ProductDetails> getTotalRevenue = await revenueRepository.GetTotalRevenueByProductAsync(fromDate, toDate);
                return getTotalRevenue != null ? Ok(getTotalRevenue) : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        [HttpGet("GetTotalRevenueByRegion")]
        public async Task<IActionResult> GetTotalRevenueByRegionAsync(DateTime fromDate, DateTime toDate)
        {
            try
            {
                List<ProductDetails> getTotalRevenue = await revenueRepository.GetTotalRevenueByProductAsync(fromDate, toDate);
                return getTotalRevenue != null ? Ok(getTotalRevenue) : NotFound();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
