using ECommerce_BLL;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace E_Commerce.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DashboardController : ControllerBase
    {
        private readonly DashboardService _dashboardService;

        public DashboardController(DashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        [HttpGet("monthly-revenue")]
        public async Task<IActionResult> GetMonthlyRevenue()
            => Ok(await _dashboardService.GetMonthlyRevenueAsync());

        [HttpGet("order-stats")]
        public async Task<IActionResult> GetOrderStats()
            => Ok(await _dashboardService.GetOrderStatsAsync());

        [HttpGet("latest-transactions")]
        public async Task<IActionResult> GetLatestTransactions()
            => Ok(await _dashboardService.GetLatestTransactionsAsync());

        [HttpGet("top-products")]
        public async Task<IActionResult> GetTopProducts()
            => Ok(await _dashboardService.GetTopProductsAsync());
    }
}
