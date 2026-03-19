using ApplicationLayer.DTOs.Request.Brands;
using ApplicationLayer.Services.Brand;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ControllerLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BrandController : ControllerBase
    {
        private readonly IBrandService _brandService;

        public BrandController(IBrandService brandService)
        {
            _brandService = brandService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllBrands()
        {
            var result = await _brandService.GetAllBrandsAsync();
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActiveBrands()
        {
            var result = await _brandService.GetActiveBrandsAsync();
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBrandById(Guid id)
        {
            var result = await _brandService.GetBrandByIdAsync(id);
            return StatusCode((int)result.Code, result);
        }


        [HttpGet("slug/{slug}")]
        public async Task<IActionResult> GetBrandBySlug(string slug)
        {
            var result = await _brandService.GetBrandBySlugAsync(slug);
            return StatusCode((int)result.Code, result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateBrand([FromBody] CreateBrandReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _brandService.CreateBrandAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpPut]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateBrand([FromBody] UpdateBrandReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _brandService.UpdateBrandAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteBrand(Guid id)
        {
            var result = await _brandService.DeleteBrandAsync(id);
            return StatusCode((int)result.Code, result);
        }
    }
}
