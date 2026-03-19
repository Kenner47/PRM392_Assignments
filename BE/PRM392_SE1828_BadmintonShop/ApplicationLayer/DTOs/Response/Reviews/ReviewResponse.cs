using System;
using System.Collections.Generic;

namespace ApplicationLayer.DTOs.Response.Reviews
{
    public class ReviewResp
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string ProductName { get; set; }
        public Guid UserId { get; set; }
        public string UserName { get; set; }
        public string? UserAvatar { get; set; }
        public int Rating { get; set; }
        public string? Comment { get; set; }
        public bool IsVerifiedPurchase { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ReviewListResp
    {
        public List<ReviewResp> Reviews { get; set; }
        public PaginationResp Pagination { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
    }

    public class ReviewSummaryResp
    {
        public Guid ProductId { get; set; }
        public double AverageRating { get; set; }
        public int TotalReviews { get; set; }
        public Dictionary<int, int> RatingDistribution { get; set; } // Key: Rating (1-5), Value: Count
    }
}
