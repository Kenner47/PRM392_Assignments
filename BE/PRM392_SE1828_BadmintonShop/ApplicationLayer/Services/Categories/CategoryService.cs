using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Categories;
using ApplicationLayer.DTOs.Response.Categories;
using AutoMapper;
using DomainLayer.Entities;
using DomainLayer.InterfaceRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.Categories
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<CategoryListResp>> GetAllCategoriesAsync()
        {
            try
            {
                var categories = await _categoryRepository.GetAllAsync();
                var categoryResps = _mapper.Map<List<CategoryResp>>(categories);

                var response = new CategoryListResp
                {
                    Categories = categoryResps
                };

                return ApiResponse<CategoryListResp>.SuccessResponse(response, "L?y danh sách danh m?c thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CategoryListResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<CategoryResp>> GetCategoryByIdAsync(Guid id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return ApiResponse<CategoryResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm th?y danh m?c"
                    );
                }

                var categoryResp = _mapper.Map<CategoryResp>(category);
                return ApiResponse<CategoryResp>.SuccessResponse(categoryResp, "L?y thông tin danh m?c thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CategoryResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<CategoryResp>> GetCategoryBySlugAsync(string slug)
        {
            try
            {
                var category = await _categoryRepository.GetBySlugAsync(slug);
                if (category == null)
                {
                    return ApiResponse<CategoryResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm th?y danh m?c"
                    );
                }

                var categoryResp = _mapper.Map<CategoryResp>(category);
                return ApiResponse<CategoryResp>.SuccessResponse(categoryResp, "L?y thông tin danh m?c thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CategoryResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<CategoryResp>> CreateCategoryAsync(CreateCategoryReq request)
        {
            try
            {
                var category = _mapper.Map<Category>(request);
                
                // Generate slug if not provided
                if (string.IsNullOrWhiteSpace(category.Slug))
                {
                    category.Slug = GenerateSlug(request.CategoryName);
                }

                await _categoryRepository.AddAsync(category);
                await _categoryRepository.SaveChangesAsync();

                var categoryResp = _mapper.Map<CategoryResp>(category);
                return ApiResponse<CategoryResp>.SuccessResponse(categoryResp, "T?o danh m?c thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CategoryResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<CategoryResp>> UpdateCategoryAsync(UpdateCategoryReq request)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(request.Id);
                if (category == null)
                {
                    return ApiResponse<CategoryResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm th?y danh m?c"
                    );
                }

                _mapper.Map(request, category);
                
                // Generate slug if not provided
                if (string.IsNullOrWhiteSpace(category.Slug))
                {
                    category.Slug = GenerateSlug(request.CategoryName);
                }

                _categoryRepository.Update(category);
                await _categoryRepository.SaveChangesAsync();

                var categoryResp = _mapper.Map<CategoryResp>(category);
                return ApiResponse<CategoryResp>.SuccessResponse(categoryResp, "C?p nh?t danh m?c thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<CategoryResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<bool>> DeleteCategoryAsync(Guid id)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(id);
                if (category == null)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm th?y danh m?c"
                    );
                }

                _categoryRepository.Delete(category);
                await _categoryRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Xóa danh m?c thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        private string GenerateSlug(string text)
        {
            // Convert to lowercase
            text = text.ToLowerInvariant();

            // Replace Vietnamese characters
            text = Regex.Replace(text, "[áà?ã???????â?????]", "a");
            text = Regex.Replace(text, "[éè???ê?????]", "e");
            text = Regex.Replace(text, "[íì???]", "i");
            text = Regex.Replace(text, "[óò?õ?ô???????????]", "o");
            text = Regex.Replace(text, "[úù?????????]", "u");
            text = Regex.Replace(text, "[ý????]", "y");
            text = Regex.Replace(text, "?", "d");

            // Remove invalid chars
            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");

            // Convert multiple spaces into one space
            text = Regex.Replace(text, @"\s+", " ").Trim();

            // Replace spaces with hyphens
            text = Regex.Replace(text, @"\s", "-");

            return text;
        }
    }
}
