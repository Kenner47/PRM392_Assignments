using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Request.Categories
{
    public class CreateCategoryReq
    {
        [Required(ErrorMessage = "Tên danh m?c là b?t bu?c")]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [StringLength(100)]
        public string? Slug { get; set; }

        public string? Description { get; set; }

        [StringLength(255)]
        public string? ImageUrl { get; set; }
    }

    public class UpdateCategoryReq
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Tên danh m?c là b?t bu?c")]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [StringLength(100)]
        public string? Slug { get; set; }

        public string? Description { get; set; }

        [StringLength(255)]
        public string? ImageUrl { get; set; }
    }
}
