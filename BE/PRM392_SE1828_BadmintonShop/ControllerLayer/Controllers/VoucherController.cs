using ApplicationLayer.DTOs.Request.Vouchers;
using ApplicationLayer.Services.Vouchers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ControllerLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VoucherController : ControllerBase
    {
        private readonly IVoucherSerice _voucherService;

        public VoucherController(IVoucherSerice voucherService)
        {
            _voucherService = voucherService;
        }

        [HttpGet]
        public async Task<IActionResult> GetActiveVouchers()
        {
            var result = await _voucherService.GetActiveVouchersAsync();
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("all")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllVouchers()
        {
            var result = await _voucherService.GetAllVouchersAsync();
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetVoucherById(Guid id)
        {
            var result = await _voucherService.GetVoucherByIdAsync(id);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("code/{code}")]
        public async Task<IActionResult> GetVoucherByCode(string code)
        {
            var result = await _voucherService.GetVoucherByCodeAsync(code);
            return StatusCode((int)result.Code, result);
        }

        [HttpPost("validate")]
        [Authorize]
        public async Task<IActionResult> ValidateVoucher([FromBody] ValidateVoucherReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _voucherService.ValidateVoucherAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateVoucher([FromBody] CreateVoucherReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _voucherService.CreateVoucherAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpPut]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateVoucher([FromBody] UpdateVoucherReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _voucherService.UpdateVoucherAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteVoucher(Guid id)
        {
            var result = await _voucherService.DeleteVoucherAsync(id);
            return StatusCode((int)result.Code, result);
        }
    }
}
