using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Response.Categories
{
    public class CategoryResp
    {
        public Guid Id { get; set; }
        public string CategoryName { get; set; }
        public string Slug { get; set; }
        public string? Description { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CategoryListResp
    {
        public List<CategoryResp> Categories { get; set; }
        public PaginationResp? Pagination { get; set; }
    }
}
