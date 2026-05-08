using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NovieTech.API.Core.DTOs.Common;
using NovieTech.API.Core.Interfaces;

namespace NovieTech.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class DashboardController : ControllerBase
    {
        private readonly IDashboardService _dashboardService;

        public DashboardController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        /// <summary>
        /// Get sales KPI data
        /// </summary>
        [HttpGet("sales-kpi")]
        public async Task<ActionResult<ApiResponse<SalesKPIDto>>> GetSalesKPI([FromQuery] string period = "month", [FromQuery] int? branchId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _dashboardService.GetSalesKPIAsync(period, branchId, cancellationToken);
                return Ok(new ApiResponse<SalesKPIDto>
                {
                    Success = true,
                    Message = "Sales KPI retrieved successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<SalesKPIDto>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Get inventory status
        /// </summary>
        [HttpGet("inventory-status")]
        [Authorize(Roles = "Inventory Staff,Manager,Administrator")]
        public async Task<ActionResult<ApiResponse<InventoryStatusDto>>> GetInventoryStatus([FromQuery] int? branchId = null, CancellationToken cancellationToken = default)
        {
            try
            {
                var result = await _dashboardService.GetInventoryStatusAsync(branchId, cancellationToken);
                return Ok(new ApiResponse<InventoryStatusDto>
                {
                    Success = true,
                    Message = "Inventory status retrieved successfully",
                    Data = result
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new ApiResponse<InventoryStatusDto>
                {
                    Success = false,
                    Message = $"An error occurred: {ex.Message}"
                });
            }
        }
    }
}

