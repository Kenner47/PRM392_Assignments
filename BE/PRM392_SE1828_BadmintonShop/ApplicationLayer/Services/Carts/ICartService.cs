using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Carts;
using ApplicationLayer.DTOs.Response.Carts;
using System;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Carts
{
    public interface ICartService
    {
        Task<ApiResponse<CartResp>> GetCartAsync();
        Task<ApiResponse<CartResp>> AddToCartAsync(AddToCartReq request);
        Task<ApiResponse<CartResp>> UpdateCartItemAsync(UpdateCartItemReq request);
        Task<ApiResponse<bool>> RemoveCartItemAsync(Guid cartItemId);
        Task<ApiResponse<bool>> ClearCartAsync();
    }
}
