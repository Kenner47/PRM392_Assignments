using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Products;
using ApplicationLayer.DTOs.Response.Products;
using System;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Products
{
    public interface IProductService
    {
        Task<ApiResponse<ProductListResp>> GetAllProductsAsync(PaginationReq pagination);
        Task<ApiResponse<ProductDetailResp>> GetProductByIdAsync(Guid id);
        Task<ApiResponse<ProductDetailResp>> GetProductBySlugAsync(string slug);
        Task<ApiResponse<ProductListResp>> SearchProductsAsync(ProductSearchReq request);
        Task<ApiResponse<ProductListResp>> GetProductsByCategoryAsync(Guid categoryId, PaginationReq pagination);
        Task<ApiResponse<ProductListResp>> GetProductsByBrandAsync(Guid brandId, PaginationReq pagination);
        Task<ApiResponse<ProductResp>> CreateProductAsync(CreateProductReq request);
        Task<ApiResponse<ProductResp>> UpdateProductAsync(UpdateProductReq request);
        Task<ApiResponse<bool>> DeleteProductAsync(Guid id);
        Task<ApiResponse<ProductVariantResp>> AddProductVariantAsync(Guid productId, CreateProductVariantReq request);
        Task<ApiResponse<ProductVariantResp>> UpdateProductVariantAsync(UpdateProductVariantReq request);
    }
}
