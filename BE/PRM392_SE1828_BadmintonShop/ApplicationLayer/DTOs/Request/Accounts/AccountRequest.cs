using System.ComponentModel.DataAnnotations;

namespace ApplicationLayer.DTOs.Request.Accounts
{
    public class UpdateProfileReq
    {
        [Required(ErrorMessage = "H? tên là b?t bu?c")]
        [StringLength(100)]
        public string FullName { get; set; }

        [Phone(ErrorMessage = "S? ?i?n tho?i không h?p l?")]
        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? AvatarUrl { get; set; }
    }

    public class ChangePasswordReq
    {
        [Required(ErrorMessage = "M?t kh?u hi?n t?i là b?t bu?c")]
        public string CurrentPassword { get; set; }

        [Required(ErrorMessage = "M?t kh?u m?i là b?t bu?c")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "M?t kh?u ph?i t? 6-100 ký t?")]
        public string NewPassword { get; set; }

        [Required(ErrorMessage = "Xác nh?n m?t kh?u là b?t bu?c")]
        [Compare("NewPassword", ErrorMessage = "M?t kh?u xác nh?n không kh?p")]
        public string ConfirmPassword { get; set; }
    }
}
