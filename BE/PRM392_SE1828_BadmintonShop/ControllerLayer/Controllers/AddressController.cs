using ApplicationLayer.DTOs.Request.Addresses;
using ApplicationLayer.Services.Addresses;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Security.Claims;
using System.Threading.Tasks;

namespace ControllerLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AddressController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        private Guid GetUserId()
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            return Guid.Parse(userIdClaim);
        }

        [HttpGet]
        public async Task<IActionResult> GetUserAddresses()
        {
            var userId = GetUserId();
            var result = await _addressService.GetUserAddressesAsync(userId);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("default")]
        public async Task<IActionResult> GetDefaultAddress()
        {
            var userId = GetUserId();
            var result = await _addressService.GetDefaultAddressAsync(userId);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetAddressById(Guid id)
        {
            var userId = GetUserId();
            var result = await _addressService.GetAddressByIdAsync(id, userId);
            return StatusCode((int)result.Code, result);
        }

        [HttpPost]
        public async Task<IActionResult> CreateAddress([FromBody] CreateAddressReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _addressService.CreateAddressAsync(request, userId);
            return StatusCode((int)result.Code, result);
        }

        [HttpPut]
        public async Task<IActionResult> UpdateAddress([FromBody] UpdateAddressReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var userId = GetUserId();
            var result = await _addressService.UpdateAddressAsync(request, userId);
            return StatusCode((int)result.Code, result);
        }

        [HttpPatch("{id}/set-default")]
        public async Task<IActionResult> SetDefaultAddress(Guid id)
        {
            var userId = GetUserId();
            var result = await _addressService.SetDefaultAddressAsync(id, userId);
            return StatusCode((int)result.Code, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAddress(Guid id)
        {
            var userId = GetUserId();
            var result = await _addressService.DeleteAddressAsync(id, userId);
            return StatusCode((int)result.Code, result);
        }
    }
}
