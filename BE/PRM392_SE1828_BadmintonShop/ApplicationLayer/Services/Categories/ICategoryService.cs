using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Categories;
using ApplicationLayer.DTOs.Response.Categories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Categories
{
    public interface ICategoryService
    {
        Task<ApiResponse<CategoryListResp>> GetAllCategoriesAsync();
        Task<ApiResponse<CategoryResp>> GetCategoryByIdAsync(Guid id);
        Task<ApiResponse<CategoryResp>> GetCategoryBySlugAsync(string slug);
        Task<ApiResponse<CategoryResp>> CreateCategoryAsync(CreateCategoryReq request);
        Task<ApiResponse<CategoryResp>> UpdateCategoryAsync(UpdateCategoryReq request);
        Task<ApiResponse<bool>> DeleteCategoryAsync(Guid id);
    }
}
