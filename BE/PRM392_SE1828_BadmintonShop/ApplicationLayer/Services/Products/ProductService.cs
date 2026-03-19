using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Products;
using ApplicationLayer.DTOs.Response.Products;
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

namespace ApplicationLayer.Services.Products
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IProductVariantRepository _variantRepository;
        private readonly IProductImageRepository _imageRepository;
        private readonly ICategoryRepository _categoryRepository;
        private readonly IBrandRepository _brandRepository;
        private readonly IReviewRepository _reviewRepository;
        private readonly IMapper _mapper;

        public ProductService(
            IProductRepository productRepository,
            IProductVariantRepository variantRepository,
            IProductImageRepository imageRepository,
            ICategoryRepository categoryRepository,
            IBrandRepository brandRepository,
            IReviewRepository reviewRepository,
            IMapper mapper)
        {
            _productRepository = productRepository;
            _variantRepository = variantRepository;
            _imageRepository = imageRepository;
            _categoryRepository = categoryRepository;
            _brandRepository = brandRepository;
            _reviewRepository = reviewRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<ProductListResp>> GetAllProductsAsync(PaginationReq pagination)
        {
            try
            {
                // SỬA Ở ĐÂY: Dùng SearchProductsAsync thay vì GetPagedAsync để đảm bảo lấy được kèm Hình ảnh (ProductImages)
                var (products, totalCount) = await _productRepository.SearchProductsAsync(
                    keyword: null,
                    categoryId: null,
                    brandId: null,
                    minPrice: null,
                    maxPrice: null,
                    page: pagination.Page,
                    pageSize: pagination.PageSize
                );

                var productResps = _mapper.Map<List<ProductResp>>(products);

                var response = new ProductListResp
                {
                    Products = productResps,
                    Pagination = new PaginationResp
                    {
                        Page = pagination.Page,
                        PageSize = pagination.PageSize,
                        Total = totalCount
                    }
                };

                return ApiResponse<ProductListResp>.SuccessResponse(response, "Lấy danh sách sản phẩm thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductListResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<ProductDetailResp>> GetProductByIdAsync(Guid id)
        {
            try
            {
                var product = await _productRepository.GetByIdWithDetailsAsync(id);
                if (product == null)
                {
                    return ApiResponse<ProductDetailResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy sản phẩm"
                    );
                }

                var productResp = _mapper.Map<ProductDetailResp>(product);
                
                // Calculate average rating
                productResp.AverageRating = await _reviewRepository.GetAverageRatingAsync(id);
                productResp.TotalReviews = await _reviewRepository.CountAsync(r => r.ProductId == id && r.IsApproved);

                return ApiResponse<ProductDetailResp>.SuccessResponse(productResp, "Lấy thông tin sản phẩm thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductDetailResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<ProductDetailResp>> GetProductBySlugAsync(string slug)
        {
            try
            {
                var product = await _productRepository.GetBySlugAsync(slug);
                if (product == null)
                {
                    return ApiResponse<ProductDetailResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy sản phẩm"
                    );
                }

                var productResp = _mapper.Map<ProductDetailResp>(product);
                
                // Calculate average rating
                productResp.AverageRating = await _reviewRepository.GetAverageRatingAsync(product.Id);
                productResp.TotalReviews = await _reviewRepository.CountAsync(r => r.ProductId == product.Id && r.IsApproved);

                return ApiResponse<ProductDetailResp>.SuccessResponse(productResp, "Lấy thông tin sản phẩm thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductDetailResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<ProductListResp>> SearchProductsAsync(ProductSearchReq request)
        {
            try
            {
                var (products, totalCount) = await _productRepository.SearchProductsAsync(
                    request.Keyword,
                    request.CategoryId,
                    request.BrandId,
                    request.MinPrice,
                    request.MaxPrice,
                    request.Page,
                    request.PageSize
                );

                var productResps = _mapper.Map<List<ProductResp>>(products);

                var response = new ProductListResp
                {
                    Products = productResps,
                    Pagination = new PaginationResp
                    {
                        Page = request.Page,
                        PageSize = request.PageSize,
                        Total = totalCount
                    }
                };

                return ApiResponse<ProductListResp>.SuccessResponse(response, "Tìm kiếm sản phẩm thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductListResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<ProductListResp>> GetProductsByCategoryAsync(Guid categoryId, PaginationReq pagination)
        {
            try
            {
                var category = await _categoryRepository.GetByIdAsync(categoryId);
                if (category == null)
                {
                    return ApiResponse<ProductListResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy danh mục"
                    );
                }

                var (products, totalCount) = await _productRepository.GetPagedAsync(
                    p => p.CategoryId == categoryId && p.IsActive,
                    pagination.Page,
                    pagination.PageSize,
                    p => p.CreatedAt,
                    false
                );

                var productResps = _mapper.Map<List<ProductResp>>(products);

                var response = new ProductListResp
                {
                    Products = productResps,
                    Pagination = new PaginationResp
                    {
                        Page = pagination.Page,
                        PageSize = pagination.PageSize,
                        Total = totalCount
                    }
                };

                return ApiResponse<ProductListResp>.SuccessResponse(response, "Lấy sản phẩm theo danh mục thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductListResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<ProductListResp>> GetProductsByBrandAsync(Guid brandId, PaginationReq pagination)
        {
            try
            {
                var brand = await _brandRepository.GetByIdAsync(brandId);
                if (brand == null)
                {
                    return ApiResponse<ProductListResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy thương hiệu"
                    );
                }

                var (products, totalCount) = await _productRepository.GetPagedAsync(
                    p => p.BrandId == brandId && p.IsActive,
                    pagination.Page,
                    pagination.PageSize,
                    p => p.CreatedAt,
                    false
                );

                var productResps = _mapper.Map<List<ProductResp>>(products);

                var response = new ProductListResp
                {
                    Products = productResps,
                    Pagination = new PaginationResp
                    {
                        Page = pagination.Page,
                        PageSize = pagination.PageSize,
                        Total = totalCount
                    }
                };

                return ApiResponse<ProductListResp>.SuccessResponse(response, "Lấy sản phẩm theo thương hiệu thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductListResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<ProductResp>> CreateProductAsync(CreateProductReq request)
        {
            try
            {
                // Validate category and brand
                var category = await _categoryRepository.GetByIdAsync(request.CategoryId);
                if (category == null)
                    return ApiResponse<ProductResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy danh mục");

                var brand = await _brandRepository.GetByIdAsync(request.BrandId);
                if (brand == null)
                    return ApiResponse<ProductResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy thương hiệu");

                var product = _mapper.Map<Product>(request);
                product.Id = Guid.NewGuid(); // ĐẢM BẢO TẠO SẴN ID

                // Generate slug if not provided
                if (string.IsNullOrWhiteSpace(product.Slug))
                {
                    product.Slug = GenerateSlug(request.ProductName);
                }

                await _productRepository.AddAsync(product);
                await _productRepository.SaveChangesAsync();

                // Add variants if provided
                if (request.Variants != null && request.Variants.Any())
                {
                    foreach (var variantReq in request.Variants)
                    {
                        var variant = _mapper.Map<ProductVariant>(variantReq);
                        variant.Id = Guid.NewGuid(); // ĐẢM BẢO TẠO SẴN ID
                        variant.ProductId = product.Id;
                        await _variantRepository.AddAsync(variant);
                    }
                    await _variantRepository.SaveChangesAsync();
                }

                // KHU VỰC THÊM ẢNH ĐÃ ĐƯỢC CHỈNH SỬA
                int savedImagesCount = 0;
                if (request.ImageUrls != null && request.ImageUrls.Any())
                {
                    for (int i = 0; i < request.ImageUrls.Count; i++)
                    {
                        var image = new ProductImage
                        {
                            Id = Guid.NewGuid(), // ĐẢM BẢO TẠO SẴN ID NẾU EF BỎ QUÊN
                            ProductId = product.Id,
                            ImageUrl = request.ImageUrls[i],
                            AltText = product.ProductName,
                            DisplayOrder = i + 1,
                            IsPrimary = i == 0
                        };
                        await _imageRepository.AddAsync(image);
                        savedImagesCount++;
                    }
                    await _imageRepository.SaveChangesAsync();
                }

                // Reload product with details
                var createdProduct = await _productRepository.GetByIdWithDetailsAsync(product.Id);
                var productResp = _mapper.Map<ProductResp>(createdProduct);

                // THÊM CÂU THÔNG BÁO DEBUG TRỰC TIẾP LÊN MÀN HÌNH ĐIỆN THOẠI
                string debugMsg = savedImagesCount > 0
                    ? $"Tạo sản phẩm thành công (Đã lưu {savedImagesCount} ảnh!)"
                    : "Tạo sản phẩm thành công (CẢNH BÁO: BE vẫn nhận ImageUrls là NULL)";

                return ApiResponse<ProductResp>.SuccessResponse(productResp, debugMsg);
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<ProductResp>> UpdateProductAsync(UpdateProductReq request)
        {
            try
            {
                // SỬA Ở ĐÂY: Dùng GetByIdWithDetailsAsync để lấy luôn ProductImages cũ
                var product = await _productRepository.GetByIdWithDetailsAsync(request.Id);
                if (product == null)
                    return ApiResponse<ProductResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy sản phẩm");

                _mapper.Map(request, product);

                if (string.IsNullOrWhiteSpace(product.Slug))
                {
                    product.Slug = GenerateSlug(request.ProductName);
                }

                _productRepository.Update(product);

                // --- KHU VỰC CẬP NHẬT ẢNH ---
                if (request.ImageUrls != null && request.ImageUrls.Any())
                {
                    // 1. Xóa ảnh cũ (Đơn giản hóa: Xóa hết ảnh cũ của product này)
                    if (product.ProductImages != null && product.ProductImages.Any())
                    {
                        _imageRepository.DeleteRange(product.ProductImages);
                        await _imageRepository.SaveChangesAsync();
                    }

                    // 2. Thêm ảnh mới
                    for (int i = 0; i < request.ImageUrls.Count; i++)
                    {
                        var image = new ProductImage
                        {
                            Id = Guid.NewGuid(),
                            ProductId = product.Id,
                            ImageUrl = request.ImageUrls[i],
                            AltText = product.ProductName,
                            DisplayOrder = i + 1,
                            IsPrimary = i == 0
                        };
                        await _imageRepository.AddAsync(image);
                    }
                }
                // -----------------------------

                await _productRepository.SaveChangesAsync();

                var updatedProduct = await _productRepository.GetByIdWithDetailsAsync(product.Id);
                var productResp = _mapper.Map<ProductResp>(updatedProduct);

                return ApiResponse<ProductResp>.SuccessResponse(productResp, "Cập nhật sản phẩm thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteProductAsync(Guid id)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(id);
                if (product == null)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy sản phẩm"
                    );
                }

                _productRepository.Delete(product);
                await _productRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Xóa sản phẩm thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<ProductVariantResp>> AddProductVariantAsync(Guid productId, CreateProductVariantReq request)
        {
            try
            {
                var product = await _productRepository.GetByIdAsync(productId);
                if (product == null)
                {
                    return ApiResponse<ProductVariantResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy sản phẩm"
                    );
                }

                var variant = _mapper.Map<ProductVariant>(request);

                // KHẮC PHỤC 1: Bắt buộc phải khởi tạo ID cho Variant mới
                variant.Id = Guid.NewGuid();
                variant.ProductId = productId;

                // KHẮC PHỤC 2: Chuyển đổi các giá trị NULL thành chuỗi rỗng để không bị DB từ chối
                variant.Size = variant.Size ?? "";
                variant.Color = variant.Color ?? "";
                variant.Weight = variant.Weight ?? "";
                variant.GripSize = variant.GripSize ?? "";
                variant.StringTension = variant.StringTension ?? "";
                variant.Speed = variant.Speed ?? "";
                variant.Material = variant.Material ?? "";

                await _variantRepository.AddAsync(variant);
                await _variantRepository.SaveChangesAsync();

                var variantResp = _mapper.Map<ProductVariantResp>(variant);
                return ApiResponse<ProductVariantResp>.SuccessResponse(variantResp, "Thêm biến thể thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductVariantResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<ProductVariantResp>> UpdateProductVariantAsync(UpdateProductVariantReq request)
        {
            try
            {
                var variant = await _variantRepository.GetByIdAsync(request.Id);
                if (variant == null)
                {
                    return ApiResponse<ProductVariantResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy biến thể"
                    );
                }

                _mapper.Map(request, variant);

                // KHẮC PHỤC 2 (Tương tự): Tránh lỗi NULL khi Update
                variant.Size = variant.Size ?? "";
                variant.Color = variant.Color ?? "";

                _variantRepository.Update(variant);
                await _variantRepository.SaveChangesAsync();

                var variantResp = _mapper.Map<ProductVariantResp>(variant);
                return ApiResponse<ProductVariantResp>.SuccessResponse(variantResp, "Cập nhật biến thể thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<ProductVariantResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        private string GenerateSlug(string text)
        {
            text = text.ToLowerInvariant();
            text = Regex.Replace(text, "[áàảãạăắằẳẵặâấầuẩẫậ]", "a");
            text = Regex.Replace(text, "[éèẻẽẹêếềểễệ]", "e");
            text = Regex.Replace(text, "[íìỉĩị]", "i");
            text = Regex.Replace(text, "[óòỏõọôốồổỗộơớờởỡợ]", "o");
            text = Regex.Replace(text, "[úùủũụưứừửữự]", "u");
            text = Regex.Replace(text, "[ýỳỷỹỵ]", "y");
            text = Regex.Replace(text, "đ", "d");
            text = Regex.Replace(text, @"[^a-z0-9\s-]", "");
            text = Regex.Replace(text, @"\s+", " ").Trim();
            text = Regex.Replace(text, @"\s", "-");
            return text;
        }
    }
}
