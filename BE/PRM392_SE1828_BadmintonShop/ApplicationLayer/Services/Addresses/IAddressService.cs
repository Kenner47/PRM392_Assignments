using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Addresses;
using ApplicationLayer.DTOs.Response.Addresses;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Addresses
{
    public interface IAddressService
    {
        Task<ApiResponse<List<AddressResp>>> GetUserAddressesAsync(Guid userId);
        Task<ApiResponse<AddressResp>> GetAddressByIdAsync(Guid id, Guid userId);
        Task<ApiResponse<AddressResp>> GetDefaultAddressAsync(Guid userId);
        Task<ApiResponse<AddressResp>> CreateAddressAsync(CreateAddressReq request, Guid userId);
        Task<ApiResponse<AddressResp>> UpdateAddressAsync(UpdateAddressReq request, Guid userId);
        Task<ApiResponse<bool>> SetDefaultAddressAsync(Guid addressId, Guid userId);
        Task<ApiResponse<bool>> DeleteAddressAsync(Guid id, Guid userId);
    }
}
