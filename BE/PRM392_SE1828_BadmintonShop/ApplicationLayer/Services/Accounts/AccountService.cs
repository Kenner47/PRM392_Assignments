using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Accounts;
using ApplicationLayer.DTOs.Response.Accounts;
using AutoMapper;
using DomainLayer.InterfaceJWT;
using DomainLayer.InterfaceRepository;
using System;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.Accounts
{
    public class AccountService : IAccountService
    {
        private readonly IUserRepository _userRepository;
        private readonly ICurrentUserService _currentUserService;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IMapper _mapper;

        public AccountService(
            IUserRepository userRepository,
            ICurrentUserService currentUserService,
            IPasswordHasher passwordHasher,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _currentUserService = currentUserService;
            _passwordHasher = passwordHasher;
            _mapper = mapper;
        }

        public async Task<ApiResponse<UserProfileResp>> GetProfileAsync()
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return ApiResponse<UserProfileResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy người dùng"
                    );
                }

                var profile = _mapper.Map<UserProfileResp>(user);
                return ApiResponse<UserProfileResp>.SuccessResponse(profile, "Lấy thông tin thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<UserProfileResp>.ErrorResponse(
                    ResponseCode.Unauthorized,
                    "Vui lòng đăng nhập"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<UserProfileResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<UserProfileResp>> UpdateProfileAsync(UpdateProfileReq request)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return ApiResponse<UserProfileResp>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy người dùng"
                    );
                }

                // Update user info
                _mapper.Map(request, user);
                _userRepository.Update(user);
                await _userRepository.SaveChangesAsync();

                var profile = _mapper.Map<UserProfileResp>(user);
                return ApiResponse<UserProfileResp>.SuccessResponse(profile, "Cập nhật thông tin thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<UserProfileResp>.ErrorResponse(
                    ResponseCode.Unauthorized,
                    "Vui lòng đăng nhập"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<UserProfileResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<bool>> ChangePasswordAsync(ChangePasswordReq request)
        {
            try
            {
                var userId = _currentUserService.GetUserId();

                var user = await _userRepository.GetByIdAsync(userId);
                if (user == null)
                {
                    return ApiResponse<bool>.ErrorResponse(
                        ResponseCode.NotFound,
                        "Không tìm thấy người dùng"
                    );
                }

                // Verify current password
                if (!_passwordHasher.VerifyPassword(request.CurrentPassword, user.Password))
                {
                    return ApiResponse<bool>.ErrorResponse(
                        ResponseCode.BadRequest,
                        "Mật khẩu hiện tại không đúng"
                    );
                }

                // Update password
                user.Password = _passwordHasher.HashPassword(request.NewPassword);
                _userRepository.Update(user);
                await _userRepository.SaveChangesAsync();

                return ApiResponse<bool>.SuccessResponse(true, "Đổi mật khẩu thành công");
            }
            catch (UnauthorizedAccessException)
            {
                return ApiResponse<bool>.ErrorResponse(
                    ResponseCode.Unauthorized,
                    "Vui lòng đăng nhập"
                );
            }
            catch (Exception ex)
            {
                return ApiResponse<bool>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }
    }
}
