using System;
using System.Collections.Generic;

namespace ApplicationLayer.DTOs.Response.Brands
{
    public class BrandResp
    {
        public Guid Id { get; set; }
        public string BrandName { get; set; }
        public string Slug { get; set; }
        public string? Description { get; set; }
        public string? LogoUrl { get; set; }
        public string? Country { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BrandListResp
    {
        public List<BrandResp> Brands { get; set; }
        public PaginationResp? Pagination { get; set; }
    }
}
