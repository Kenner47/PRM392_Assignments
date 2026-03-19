using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Vouchers;
using ApplicationLayer.DTOs.Response.Vouchers;
using AutoMapper;
using DomainLayer.Entities;
using DomainLayer.InterfaceRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.Vouchers
{
    public class VoucherService : IVoucherSerice
    {
        private readonly IVoucherRepository _voucherRepository;
        private readonly IMapper _mapper;

        public VoucherService(IVoucherRepository voucherRepository, IMapper mapper)
        {
            _voucherRepository = voucherRepository;
            _mapper = mapper;
        }

        public async Task<ApiResponse<VoucherListResp>> GetActiveVouchersAsync()
        {
            try
            {
                var vouchers = await _voucherRepository.GetActiveVouchersAsync();
                var voucherResps = _mapper.Map<List<VoucherResp>>(vouchers);

                var response = new VoucherListResp { Vouchers = voucherResps };
                return ApiResponse<VoucherListResp>.SuccessResponse(response, "Lấy danh sách voucher thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<VoucherListResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<VoucherListResp>> GetAllVouchersAsync()
        {
            try
            {
                var vouchers = await _voucherRepository.GetAllAsync();
                var voucherResps = _mapper.Map<List<VoucherResp>>(vouchers);

                var response = new VoucherListResp { Vouchers = voucherResps };
                return ApiResponse<VoucherListResp>.SuccessResponse(response, "Lấy tất cả voucher thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<VoucherListResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<VoucherResp>> GetVoucherByIdAsync(Guid id)
        {
            try
            {
                var voucher = await _voucherRepository.GetByIdAsync(id);
                if (voucher == null)
                {
                    return ApiResponse<VoucherResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy voucher");
                }

                var voucherResp = _mapper.Map<VoucherResp>(voucher);
                return ApiResponse<VoucherResp>.SuccessResponse(voucherResp, "Lấy thông tin voucher thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<VoucherResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<VoucherResp>> GetVoucherByCodeAsync(string code)
        {
            try
            {
                var voucher = await _voucherRepository.GetByCodeAsync(code);
                if (voucher == null)
                {
                    return ApiResponse<VoucherResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy voucher");
                }

                var voucherResp = _mapper.Map<VoucherResp>(voucher);
                return ApiResponse<VoucherResp>.SuccessResponse(voucherResp, "Lấy thông tin voucher thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<VoucherResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<VoucherValidationResp>> ValidateVoucherAsync(ValidateVoucherReq request)
        {
            try
            {
                var voucher = await _voucherRepository.GetByCodeAsync(request.Code);
                
                if (voucher == null)
                {
                    return ApiResponse<VoucherValidationResp>.SuccessResponse(
                        new VoucherValidationResp { IsValid = false, Message = "Mã voucher không tồn tại", DiscountAmount = 0 }
                    );
                }

                if (!voucher.IsActive)
                {
                    return ApiResponse<VoucherValidationResp>.SuccessResponse(
                        new VoucherValidationResp { IsValid = false, Message = "Voucher đã bị vô hiệu hóa", DiscountAmount = 0 }
                    );
                }

                var now = DateTime.UtcNow;
                if (now < voucher.StartDate || now > voucher.EndDate)
                {
                    return ApiResponse<VoucherValidationResp>.SuccessResponse(
                        new VoucherValidationResp { IsValid = false, Message = "Voucher đã hết hạn hoặc chưa đến thời gian sử dụng", DiscountAmount = 0 }
                    );
                }

                if (voucher.UsedCount >= voucher.UsageLimit)
                {
                    return ApiResponse<VoucherValidationResp>.SuccessResponse(
                        new VoucherValidationResp { IsValid = false, Message = "Voucher đã hết lượt sử dụng", DiscountAmount = 0 }
                    );
                }

                if (request.OrderAmount < voucher.MinimumOrderAmount)
                {
                    return ApiResponse<VoucherValidationResp>.SuccessResponse(
                        new VoucherValidationResp { IsValid = false, Message = $"Đơn hàng tối thiểu {voucher.MinimumOrderAmount:N0}đ", DiscountAmount = 0 }
                    );
                }

                decimal discount = 0;
                if (voucher.DiscountAmount > 0)
                {
                    discount = voucher.DiscountAmount;
                }
                else if (voucher.DiscountPercentage > 0)
                {
                    discount = request.OrderAmount * voucher.DiscountPercentage / 100;
                    if (voucher.MaximumDiscountAmount > 0 && discount > voucher.MaximumDiscountAmount)
                    {
                        discount = voucher.MaximumDiscountAmount;
                    }
                }

                return ApiResponse<VoucherValidationResp>.SuccessResponse(
                    new VoucherValidationResp
                    {
                        IsValid = true,
                        Message = "Voucher hợp lệ",
                        DiscountAmount = discount,
                        Voucher = _mapper.Map<VoucherResp>(voucher)
                    },
                    "Áp dụng voucher thành công"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<VoucherValidationResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<VoucherResp>> CreateVoucherAsync(CreateVoucherReq request)
        {
            try
            {
                var existingVoucher = await _voucherRepository.GetByCodeAsync(request.Code);
                if (existingVoucher != null)
                {
                    return ApiResponse<VoucherResp>.ErrorResponse(ResponseCode.BadRequest, "Mã voucher đã tồn tại");
                }

                var voucher = _mapper.Map<Voucher>(request);
                voucher.UsedCount = 0;

                await _voucherRepository.AddAsync(voucher);
                await _voucherRepository.SaveChangesAsync();

                var voucherResp = _mapper.Map<VoucherResp>(voucher);
                return ApiResponse<VoucherResp>.SuccessResponse(voucherResp, "Tạo voucher thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<VoucherResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<VoucherResp>> UpdateVoucherAsync(UpdateVoucherReq request)
        {
            try
            {
                var voucher = await _voucherRepository.GetByIdAsync(request.Id);
                if (voucher == null)
                {
                    return ApiResponse<VoucherResp>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy voucher");
                }

                _mapper.Map(request, voucher);
                _voucherRepository.Update(voucher);
                await _voucherRepository.SaveChangesAsync();

                var voucherResp = _mapper.Map<VoucherResp>(voucher);
                return ApiResponse<VoucherResp>.SuccessResponse(voucherResp, "Cập nhật voucher thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<VoucherResp>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }

        public async Task<ApiResponse<bool>> DeleteVoucherAsync(Guid id)
        {
            try
            {
                var voucher = await _voucherRepository.GetByIdAsync(id);
                if (voucher == null)
                {
                    return ApiResponse<bool>.ErrorResponse(ResponseCode.NotFound, "Không tìm thấy voucher");
                }

                _voucherRepository.Delete(voucher);
                await _voucherRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Xóa voucher thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(ResponseCode.InternalError, $"Lỗi: {ex.Message}");
            }
        }
    }
}
