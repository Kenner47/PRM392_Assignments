using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Brands;
using ApplicationLayer.DTOs.Response.Brands;
using System;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Brand
{
    public interface IBrandService
    {
        Task<ApiResponse<BrandListResp>> GetAllBrandsAsync();
        Task<ApiResponse<BrandListResp>> GetActiveBrandsAsync();
        Task<ApiResponse<BrandResp>> GetBrandByIdAsync(Guid id);
        Task<ApiResponse<BrandResp>> GetBrandBySlugAsync(string slug);
        Task<ApiResponse<BrandResp>> CreateBrandAsync(CreateBrandReq request);
        Task<ApiResponse<BrandResp>> UpdateBrandAsync(UpdateBrandReq request);
        Task<ApiResponse<bool>> DeleteBrandAsync(Guid id);
    }
}
