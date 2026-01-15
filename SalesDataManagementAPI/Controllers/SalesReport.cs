using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalesDataManagementAPI.DataTranser;
using SalesDataManagementAPI.Domain;

namespace SalesDataManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReport : ControllerBase
    {
        private readonly IRevenueCalculationService _revenueCalculationService;

        public SalesReport(IRevenueCalculationService revenueCalculationService)
        {
            _revenueCalculationService = revenueCalculationService;
        }

        [HttpPost]
        [Route("TotalRevenue")]
        public IActionResult GetRevenue(DateFilter dateFilter)
        {
            var revenue = _revenueCalculationService.CalculateTotalRevenue(dateFilter);
            return Ok(revenue);
        }

        [HttpPost]
        [Route("TotalRevenueByProduct")]
        public IActionResult GetRevenueByProduct(DateFilter dateFilter,string productId)
        {
            var revenue = _revenueCalculationService.CalculateRevenueByProduct(dateFilter,productId);
            return Ok(revenue);
        }

        [HttpPost]
        [Route("TotalRevenueByCategory")]
        public IActionResult GetRevenueByCategory(DateFilter dateFilter,string category)
        {
            var revenue = _revenueCalculationService.CalculateRevenueByCategory(dateFilter,category);
            return Ok(revenue);
        }

        [HttpPost]
        [Route("TotalRevenueByRegion")]
        public IActionResult GetRevenue(DateFilter dateFilter, string region)
        {
            var revenue = _revenueCalculationService.CalculateRevenueByRegion(dateFilter,region);
            return Ok(revenue);
        }
    }
}
