using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Brands;
using ApplicationLayer.DTOs.Response.Brands;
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

namespace ApplicationLayer.Services.Brand
{
    public class BrandService : IBrandService
    {
        private readonly IBrandRepository _brandRepository;
        private readonly IMapper _mapper;

        public BrandService(IBrandRepository brandRepository, IMapper mapper)
        {
            _brandRepository = brandRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<BrandListResp>> GetAllBrandsAsync()
        {
            try
            {
                var brands = await _brandRepository.GetAllAsync();
                var brandResps = _mapper.Map<List<BrandResp>>(brands);

                var response = new BrandListResp
                {
                    Brands = brandResps
                };

                return ApiResponse<BrandListResp>.SuccessResponse(response, "Lấy danh sách thương hiệu thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<BrandListResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<BrandListResp>> GetActiveBrandsAsync()
        {
            try
            {
                var brands = await _brandRepository.GetActiveBrandsAsync();
                var brandResps = _mapper.Map<List<BrandResp>>(brands);

                var response = new BrandListResp
                {
                    Brands = brandResps
                };

                return ApiResponse<BrandListResp>.SuccessResponse(response, "Lấy danh sách thương hiệu đang hoạt động thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<BrandListResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<BrandResp>> GetBrandByIdAsync(Guid id)
        {
            try
            {
                var brand = await _brandRepository.GetByIdAsync(id);
                if (brand == null)
                {
                    return ApiResponse<BrandResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy thương hiệu"
                    );
                }

                var brandResp = _mapper.Map<BrandResp>(brand);
                return ApiResponse<BrandResp>.SuccessResponse(brandResp, "Lấy thông tin thương hiệu thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<BrandResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<BrandResp>> GetBrandBySlugAsync(string slug)
        {
            try
            {
                var brand = await _brandRepository.GetBySlugAsync(slug);
                if (brand == null)
                {
                    return ApiResponse<BrandResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy thương hiệu"
                    );
                }

                var brandResp = _mapper.Map<BrandResp>(brand);
                return ApiResponse<BrandResp>.SuccessResponse(brandResp, "Lấy thông tin thương hiệu thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<BrandResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<BrandResp>> CreateBrandAsync(CreateBrandReq request)
        {
            try
            {
                var brand = _mapper.Map<DomainLayer.Entities.Brand>(request);
                
                // Generate slug if not provided
                if (string.IsNullOrWhiteSpace(brand.Slug))
                {
                    brand.Slug = GenerateSlug(request.BrandName);
                }

                await _brandRepository.AddAsync(brand);
                await _brandRepository.SaveChangesAsync();

                var brandResp = _mapper.Map<BrandResp>(brand);
                return ApiResponse<BrandResp>.SuccessResponse(brandResp, "Tạo thương hiệu thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<BrandResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<BrandResp>> UpdateBrandAsync(UpdateBrandReq request)
        {
            try
            {
                var brand = await _brandRepository.GetByIdAsync(request.Id);
                if (brand == null)
                {
                    return ApiResponse<BrandResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy thương hiệu"
                    );
                }

                _mapper.Map(request, brand);
                
                // Generate slug if not provided
                if (string.IsNullOrWhiteSpace(brand.Slug))
                {
                    brand.Slug = GenerateSlug(request.BrandName);
                }

                _brandRepository.Update(brand);
                await _brandRepository.SaveChangesAsync();

                var brandResp = _mapper.Map<BrandResp>(brand);
                return ApiResponse<BrandResp>.SuccessResponse(brandResp, "Cập nhật thương hiệu thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<BrandResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<bool>> DeleteBrandAsync(Guid id)
        {
            try
            {
                var brand = await _brandRepository.GetByIdAsync(id);
                if (brand == null)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy thương hiệu"
                    );
                }

                _brandRepository.Delete(brand);
                await _brandRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Xóa thương hiệu thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        private string GenerateSlug(string text)
        {
            // Convert to lowercase
            text = text.ToLowerInvariant();

            // Replace Vietnamese characters
            text = Regex.Replace(text, "[áàảãạăắằẳẵặâấầẩẫậ]", "a");
            text = Regex.Replace(text, "[éèẻẽẹêếềểễệ]", "e");
            text = Regex.Replace(text, "[íìỉĩị]", "i");
            text = Regex.Replace(text, "[óòỏõọôốồổỗộơớờởỡợ]", "o");
            text = Regex.Replace(text, "[úùủũụưứừửữự]", "u");
            text = Regex.Replace(text, "[ýỳỷỹỵ]", "y");
            text = Regex.Replace(text, "đ", "d");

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
