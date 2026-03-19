using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Products;
using ApplicationLayer.Services.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ControllerLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts([FromQuery] PaginationReq pagination)
        {
            var result = await _productService.GetAllProductsAsync(pagination);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProductById(Guid id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("slug/{slug}")]
        public async Task<IActionResult> GetProductBySlug(string slug)
        {
            var result = await _productService.GetProductBySlugAsync(slug);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchProducts([FromQuery] ProductSearchReq request)
        {
            var result = await _productService.SearchProductsAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetProductsByCategory(Guid categoryId, [FromQuery] PaginationReq pagination)
        {
            var result = await _productService.GetProductsByCategoryAsync(categoryId, pagination);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("brand/{brandId}")]
        public async Task<IActionResult> GetProductsByBrand(Guid brandId, [FromQuery] PaginationReq pagination)
        {
            var result = await _productService.GetProductsByBrandAsync(brandId, pagination);
            return StatusCode((int)result.Code, result);
        }

        [HttpPost]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateProduct([FromBody] CreateProductReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _productService.CreateProductAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpPut]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProduct([FromBody] UpdateProductReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _productService.UpdateProductAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpDelete("{id}")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var result = await _productService.DeleteProductAsync(id);
            return StatusCode((int)result.Code, result);
        }

        [HttpPost("{productId}/variant")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> AddProductVariant(Guid productId, [FromBody] CreateProductVariantReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _productService.AddProductVariantAsync(productId, request);
            return StatusCode((int)result.Code, result);
        }

        [HttpPut("variant")]
        //[Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateProductVariant([FromBody] UpdateProductVariantReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _productService.UpdateProductVariantAsync(request);
            return StatusCode((int)result.Code, result);
        }
    }
}
