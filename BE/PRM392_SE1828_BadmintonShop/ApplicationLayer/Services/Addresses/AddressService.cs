using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Addresses;
using ApplicationLayer.DTOs.Response.Addresses;
using AutoMapper;
using DomainLayer.Entities;
using DomainLayer.InterfaceJWT;
using DomainLayer.InterfaceRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.Addresses
{
    public class AddressService : IAddressService
    {
        private readonly IAddressRepository _addressRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IMapper _mapper;

        public AddressService(
            IAddressRepository addressRepository,
            ICurrentUserService currentUserService,
            IMapper mapper)
        {
            _addressRepository = addressRepository;
            _currentUserService = currentUserService;
            _mapper = mapper;
        }

        public async Task<ApiResponse<List<AddressResp>>> GetUserAddressesAsync(Guid userId)
        {
            try
            {
                var addresses = await _addressRepository.GetByUserIdAsync(userId);
                var addressResps = _mapper.Map<List<AddressResp>>(addresses);

                return ApiResponse<List<AddressResp>>.SuccessResponse(
                    addressResps,
                    "L?y danh sách ??a ch? thành công"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<List<AddressResp>>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<AddressResp>> GetAddressByIdAsync(Guid id, Guid userId)
        {
            try
            {
                var address = await _addressRepository.GetByIdAsync(id);
                if (address == null || address.UserId != userId)
                {
                    return ApiResponse<AddressResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm th?y ??a ch?"
                    );
                }

                var addressResp = _mapper.Map<AddressResp>(address);
                return ApiResponse<AddressResp>.SuccessResponse(addressResp, "L?y thông tin ??a ch? thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<AddressResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<AddressResp>> GetDefaultAddressAsync(Guid userId)
        {
            try
            {
                var address = await _addressRepository.GetDefaultAddressByUserIdAsync(userId);
                if (address == null)
                {
                    return ApiResponse<AddressResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Ch?a có ??a ch? m?c ??nh"
                    );
                }

                var addressResp = _mapper.Map<AddressResp>(address);
                return ApiResponse<AddressResp>.SuccessResponse(addressResp, "L?y ??a ch? m?c ??nh thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<AddressResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<AddressResp>> CreateAddressAsync(CreateAddressReq request, Guid userId)
        {
            try
            {
                var address = _mapper.Map<Address>(request);
                address.UserId = userId;

                // N?u là ??a ch? ??u tiên ho?c ???c ??t là m?c ??nh
                var existingAddresses = await _addressRepository.GetByUserIdAsync(userId);
                if (!existingAddresses.Any() || request.IsDefault)
                {
                    address.IsDefault = true;
                    // B? default c?a các ??a ch? khác n?u có
                    if (request.IsDefault)
                    {
                        await _addressRepository.SetDefaultAddressAsync(userId, Guid.Empty);
                    }
                }

                await _addressRepository.AddAsync(address);
                await _addressRepository.SaveChangesAsync();

                var addressResp = _mapper.Map<AddressResp>(address);
                return ApiResponse<AddressResp>.SuccessResponse(addressResp, "T?o ??a ch? thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<AddressResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<AddressResp>> UpdateAddressAsync(UpdateAddressReq request, Guid userId)
        {
            try
            {
                var address = await _addressRepository.GetByIdAsync(request.Id);
                if (address == null || address.UserId != userId)
                {
                    return ApiResponse<AddressResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm th?y ??a ch?"
                    );
                }

                // L?u giá tr? IsDefault c? tr??c khi map
                var wasDefault = address.IsDefault;

                _mapper.Map(request, address);

                // N?u ???c ??t làm m?c ??nh và tr??c ?ó không ph?i m?c ??nh
                if (request.IsDefault && !wasDefault)
                {
                    await _addressRepository.SetDefaultAddressAsync(userId, request.Id);
                }

                _addressRepository.Update(address);
                await _addressRepository.SaveChangesAsync();

                var addressResp = _mapper.Map<AddressResp>(address);
                return ApiResponse<AddressResp>.SuccessResponse(addressResp, "C?p nh?t ??a ch? thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<AddressResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<bool>> SetDefaultAddressAsync(Guid addressId, Guid userId)
        {
            try
            {
                var address = await _addressRepository.GetByIdAsync(addressId);
                if (address == null || address.UserId != userId)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm th?y ??a ch?"
                    );
                }

                await _addressRepository.SetDefaultAddressAsync(userId, addressId);
                await _addressRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "??t ??a ch? m?c ??nh thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<bool>> DeleteAddressAsync(Guid id, Guid userId)
        {
            try
            {
                var address = await _addressRepository.GetByIdAsync(id);
                if (address == null || address.UserId != userId)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm th?y ??a ch?"
                    );
                }

                // Không cho xóa ??a ch? m?c ??nh n?u còn ??a ch? khác
                if (address.IsDefault)
                {
                    var otherAddresses = await _addressRepository.GetByUserIdAsync(userId);
                    if (otherAddresses.Count() > 1)
                    {
                        return ApiResponse<bool>.ErrorResponse(
                            ResponseCode.BadRequest,
                            "Vui lòng ??t ??a ch? khác làm m?c ??nh tr??c khi xóa"
                        );
                    }
                }

                _addressRepository.Delete(address);
                await _addressRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Xóa ??a ch? thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"L?i: {ex.Message}"
                );
            }
        }
    }
}
