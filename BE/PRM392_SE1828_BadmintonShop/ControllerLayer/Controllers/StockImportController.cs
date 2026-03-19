using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.StockImports;
using ApplicationLayer.Services.StockImports;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ControllerLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize(Roles = "Admin")]
    public class StockImportController : ControllerBase
    {
        private readonly IStockImportService _stockImportService;

        public StockImportController(IStockImportService stockImportService)
        {
            _stockImportService = stockImportService;
        }

        // Tạo phiếu nhập kho mới
        [HttpPost]
        public async Task<IActionResult> CreateStockImport([FromBody] CreateStockImportReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _stockImportService.CreateStockImportAsync(request);
            return StatusCode((int)result.Code, result);
        }

        // Lấy thông tin phiếu nhập kho theo ID
        [HttpGet("{id}")]
        public async Task<IActionResult> GetStockImportById(Guid id)
        {
            var result = await _stockImportService.GetStockImportByIdAsync(id);
            return StatusCode((int)result.Code, result);
        }

        // Lấy thông tin phiếu nhập kho theo mã phiếu
        [HttpGet("code/{importCode}")]
        public async Task<IActionResult> GetStockImportByCode(string importCode)
        {
            var result = await _stockImportService.GetStockImportByCodeAsync(importCode);
            return StatusCode((int)result.Code, result);
        }

        // Tìm kiếm phiếu nhập kho
        [HttpGet]
        public async Task<IActionResult> SearchStockImports([FromQuery] SearchStockImportReq request)
        {
            var result = await _stockImportService.SearchStockImportsAsync(request);
            return StatusCode((int)result.Code, result);
        }

        // Cập nhật trạng thái phiếu nhập kho
        [HttpPut("status")]
        public async Task<IActionResult> UpdateStockImportStatus([FromBody] UpdateStockImportStatusReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _stockImportService.UpdateStockImportStatusAsync(request);
            return StatusCode((int)result.Code, result);
        }

        // Duyệt phiếu nhập kho (Pending -> Approved)
        [HttpPut("{id}/approve")]
        public async Task<IActionResult> ApproveStockImport(Guid id)
        {
            var result = await _stockImportService.ApproveStockImportAsync(id);
            return StatusCode((int)result.Code, result);
        }

        // Hoàn thành phiếu nhập kho (Approved -> Completed) - Cập nhật tồn kho
        [HttpPut("{id}/complete")]
        public async Task<IActionResult> CompleteStockImport(Guid id)
        {
            var result = await _stockImportService.CompleteStockImportAsync(id);
            return StatusCode((int)result.Code, result);
        }

        // Hủy phiếu nhập kho
        [HttpPut("{id}/cancel")]
        public async Task<IActionResult> CancelStockImport(Guid id, [FromQuery] string? reason)
        {
            var result = await _stockImportService.CancelStockImportAsync(id, reason);
            return StatusCode((int)result.Code, result);
        }

        // Lấy lịch sử biến động kho theo variant sản phẩm
        [HttpGet("history/variant/{productVariantId}")]
        public async Task<IActionResult> GetStockHistoryByVariant(Guid productVariantId, [FromQuery] PaginationReq pagination)
        {
            var result = await _stockImportService.GetStockHistoryByVariantAsync(productVariantId, pagination);
            return StatusCode((int)result.Code, result);
        }

        // Tìm kiếm lịch sử biến động kho
        [HttpGet("history")]
        public async Task<IActionResult> SearchStockHistories([FromQuery] SearchStockHistoryReq request)
        {
            var result = await _stockImportService.SearchStockHistoriesAsync(request);
            return StatusCode((int)result.Code, result);
        }

        // Lấy thông tin tồn kho của variant sản phẩm
        [HttpGet("stock/{productVariantId}")]
        public async Task<IActionResult> GetProductVariantStockInfo(Guid productVariantId)
        {
            var result = await _stockImportService.GetProductVariantStockInfoAsync(productVariantId);
            return StatusCode((int)result.Code, result);
        }
    }
}
