using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Reviews;
using ApplicationLayer.DTOs.Response.Reviews;
using System;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Reviews
{
    public interface IReviewService
    {
        Task<ApiResponse<ReviewListResp>> GetProductReviewsAsync(Guid productId, PaginationReq pagination);
        Task<ApiResponse<ReviewResp>> CreateReviewAsync(CreateReviewReq request);
        Task<ApiResponse<ReviewResp>> UpdateReviewAsync(UpdateReviewReq request);
        Task<ApiResponse<bool>> DeleteReviewAsync(Guid id);
        Task<ApiResponse<bool>> ApproveReviewAsync(Guid id);
        Task<ApiResponse<ReviewSummaryResp>> GetReviewSummaryAsync(Guid productId);
    }
}
