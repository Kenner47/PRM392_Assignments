using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Reviews;
using ApplicationLayer.Services.Reviews;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Threading.Tasks;

namespace ControllerLayer.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReviewController : ControllerBase
    {
        private readonly IReviewService _reviewService;

        public ReviewController(IReviewService reviewService)
        {
            _reviewService = reviewService;
        }

        [HttpGet("product/{productId}")]
        public async Task<IActionResult> GetProductReviews(Guid productId, [FromQuery] PaginationReq pagination)
        {
            var result = await _reviewService.GetProductReviewsAsync(productId, pagination);
            return StatusCode((int)result.Code, result);
        }

        [HttpGet("summary/{productId}")]
        public async Task<IActionResult> GetReviewSummary(Guid productId)
        {
            var result = await _reviewService.GetReviewSummaryAsync(productId);
            return StatusCode((int)result.Code, result);
        }

        [HttpPost]
        [Authorize]
        public async Task<IActionResult> CreateReview([FromBody] CreateReviewReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _reviewService.CreateReviewAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpPut]
        [Authorize]
        public async Task<IActionResult> UpdateReview([FromBody] UpdateReviewReq request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _reviewService.UpdateReviewAsync(request);
            return StatusCode((int)result.Code, result);
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteReview(Guid id)
        {
            var result = await _reviewService.DeleteReviewAsync(id);
            return StatusCode((int)result.Code, result);
        }

        [HttpPut("{id}/approve")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ApproveReview(Guid id)
        {
            var result = await _reviewService.ApproveReviewAsync(id);
            return StatusCode((int)result.Code, result);
        }
    }
}
