using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Reviews;
using ApplicationLayer.DTOs.Response.Reviews;
using AutoMapper;
using DomainLayer.Entities;
using DomainLayer.InterfaceJWT;
using DomainLayer.InterfaceRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.Reviews
{
    public class ReviewService : IReviewService
    {
        private readonly IReviewRepository _reviewRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOrderRepository _orderRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public ReviewService(
            IReviewRepository reviewRepository,
            IProductRepository productRepository,
            IOrderRepository orderRepository,
            ICurrentUserService currentUserService,
            IMapper mapper)
        {
            _reviewRepository = reviewRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        public async Task<ApiResponse<ReviewListResp>> GetProductReviewsAsync(Guid productId, PaginationReq pagination)
        {
            try
            {
                var (reviews, totalCount) = await _reviewRepository.GetPagedByProductIdAsync(productId, pagination.Page, pagination.PageSize);
                var reviewResps = _mapper.Map<List<ReviewResp>>(reviews);
                var averageRating = await _reviewRepository.GetAverageRatingAsync(productId);

                var response = new ReviewListResp
                {
                    Reviews = reviewResps,
                    Pagination = new PaginationResp
                    {
                        Page = pagination.Page,
                        PageSize = pagination.PageSize,
                        Total = totalCount
                    },
                    AverageRating = averageRating,
                    TotalReviews = totalCount
                };

                return ApiResponse<ReviewListResp>.SuccessResponse(response, "Lấy danh sách đánh giá thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ReviewListResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ReviewResp>> CreateReviewAsync(CreateReviewReq request)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var product = await _productRepository.GetByIdAsync(request.ProductId);
                if (product == null)
                {
                    return ApiResponse<ReviewResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy sản phẩm");
                }

                // Check if user already reviewed
                var existingReview = await _reviewRepository.FirstOrDefaultAsync(r => r.ProductId == request.ProductId && r.UserId == userId);
                if (existingReview != null)
                {
                    return ApiResponse<ReviewResp>.ErrorResponse(ResponseCode.BadRequest, "Bạn đã đánh giá sản phẩm này rồi");
                }

                bool isVerifiedPurchase = false;
                if (request.OrderId.HasValue)
                {
                    var order = await _orderRepository.GetByIdWithDetailsAsync(request.OrderId.Value);
                    if (order != null && order.UserId == userId)
                    {
                        isVerifiedPurchase = order.OrderDetails.Any(od => od.ProductVariant.ProductId == request.ProductId);
                    }
                }

                var review = _mapper.Map<Review>(request);
                review.UserId = userId;
                review.IsVerifiedPurchase = isVerifiedPurchase;
                review.IsApproved = false;

                await _reviewRepository.AddAsync(review);
                await _reviewRepository.SaveChangesAsync();

                var reviewResp = _mapper.Map<ReviewResp>(review);
                return ApiResponse<ReviewResp>.SuccessResponse(reviewResp, "Tạo đánh giá thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<ReviewResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<ReviewResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ReviewResp>> UpdateReviewAsync(UpdateReviewReq request)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var review = await _reviewRepository.GetByIdAsync(request.Id);
                if (review == null || review.UserId != userId)
                {
                    return ApiResponse<ReviewResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đánh giá");
                }

                _mapper.Map(request, review);
                review.IsApproved = false;

                _reviewRepository.Update(review);
                await _reviewRepository.SaveChangesAsync();

                var reviewResp = _mapper.Map<ReviewResp>(review);
                return ApiResponse<ReviewResp>.SuccessResponse(reviewResp, "Cập nhật đánh giá thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<ReviewResp>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<ReviewResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteReviewAsync(Guid id)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var review = await _reviewRepository.GetByIdAsync(id);
                if (review == null || review.UserId != userId)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đánh giá");
                }

                _reviewRepository.Delete(review);
                await _reviewRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Xóa đánh giá thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.Unauthorized, "Vui lòng đăng nhập");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> ApproveReviewAsync(Guid id)
        {
            try
            {
                var review = await _reviewRepository.GetByIdAsync(id);
                if (review == null)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy đánh giá");
                }

                review.IsApproved = true;
                _reviewRepository.Update(review);
                await _reviewRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Duyệt đánh giá thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<ReviewSummaryResp>> GetReviewSummaryAsync(Guid productId)
        {
            try
            {
                var reviews = await _reviewRepository.FindAsync(r => r.ProductId == productId && r.IsApproved);
                var reviewsList = reviews.ToList();

                var summary = new ReviewSummaryResp
                {
                    ProductId = productId,
                    AverageRating = reviewsList.Any() ? reviewsList.Average(r => r.Rating) : 0,
                    TotalReviews = reviewsList.Count,
                    RatingDistribution = new Dictionary<int, int>
                    {
                        { 5, reviewsList.Count(r => r.Rating == 5) },
                        { 4, reviewsList.Count(r => r.Rating == 4) },
                        { 3, reviewsList.Count(r => r.Rating == 3) },
                        { 2, reviewsList.Count(r => r.Rating == 2) },
                        { 1, reviewsList.Count(r => r.Rating == 1) }
                    }
                };

                return ApiResponse<ReviewSummaryResp>.SuccessResponse(summary, "Lấy thống kê đánh giá thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ReviewSummaryResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }
    }
}
