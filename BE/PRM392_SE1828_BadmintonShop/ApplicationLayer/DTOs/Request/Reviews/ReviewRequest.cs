using System;
using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs.Request.Reviews
{
    public class CreateReviewReq
    {
        [Required]
        public Guid ProductId { get; set; }

        public Guid? OrderId { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "?ánh giá ph?i t? 1-5 sao")]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }
    }

    public class UpdateReviewReq
    {
        [Required]
        public Guid Id { get; set; }

        [Required]
        [Range(1, 5, ErrorMessage = "?ánh giá ph?i t? 1-5 sao")]
        public int Rating { get; set; }

        [StringLength(1000)]
        public string? Comment { get; set; }
    }

    public class ReviewSearchReq : PaginationReq
    {
        public Guid? ProductId { get; set; }
        public int? Rating { get; set; }
        public bool? IsApproved { get; set; }
    }
}
