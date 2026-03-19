using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Vouchers;
using ApplicationLayer.DTOs.Response.Vouchers;
using System;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Vouchers
{
    public interface IVoucherSerice
    {
        Task<ApiResponse<VoucherListResp>> GetActiveVouchersAsync();
        Task<ApiResponse<VoucherListResp>> GetAllVouchersAsync();
        Task<ApiResponse<VoucherResp>> GetVoucherByIdAsync(Guid id);
        Task<ApiResponse<VoucherResp>> GetVoucherByCodeAsync(string code);
        Task<ApiResponse<VoucherValidationResp>> ValidateVoucherAsync(ValidateVoucherReq request);
        Task<ApiResponse<VoucherResp>> CreateVoucherAsync(CreateVoucherReq request);
        Task<ApiResponse<VoucherResp>> UpdateVoucherAsync(UpdateVoucherReq request);
        Task<ApiResponse<bool>> DeleteVoucherAsync(Guid id);
    }
}
