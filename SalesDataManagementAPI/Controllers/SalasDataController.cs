using Microsoft.AspNetCore.Mvc;
using SalesDataManagementAPI.Domain;

namespace SalesDataManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalasDataController : ControllerBase
    {
        private readonly ICsvDataReader _csvDataReader;
        public SalasDataController(ICsvDataReader csvDataReader)
        {
            _csvDataReader = csvDataReader;
        }
        [HttpGet]
        [Route("PopulateSalesData")]
        public IActionResult PopulateSalesData()
        {
            _csvDataReader.ParseOrders();
            return Ok("Sales data populated");
        }
    }
}
