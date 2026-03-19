using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Auths;
using ApplicationLayer.DTOs.Response.Auths;
using AutoMapper;
using DomainLayer.Entities;
using DomainLayer.InterfaceJWT;
using DomainLayer.InterfaceRepository;
using System;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.Services.Auths
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJWTService _jwtService;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IGoogleAuthService _googleAuthService;
        private readonly IMapper _mapper;

        public AuthService(
            IUserRepository userRepository,
            IJWTService jwtService,
            IPasswordHasher passwordHasher,
            IGoogleAuthService googleAuthService,
            IMapper mapper)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
            _passwordHasher = passwordHasher;
            _googleAuthService = googleAuthService;
            _mapper = mapper;
        }

        public async Task<ApiResponse<RegisterResp>> RegisterAsync(RegisterReq request)
        {
            try
            {
                // Check email exists
                var existingUser = await _userRepository.GetByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return ApiResponse<RegisterResp>.ErrorResponse(
                        ResponseCode.BadRequest,
                        "Email đã được sử dụng"
                    );
                }

                // Create user
                var user = _mapper.Map<User>(request);
                user.Password = _passwordHasher.HashPassword(request.Password);
                user.Role = UserRoleEnum.User;
                user.Status = UserStatusEnum.Active;
                user.AuthProvider = "Local";

                await _userRepository.AddAsync(user);
                await _userRepository.SaveChangesAsync();

                // Generate tokens
                var accessToken = _jwtService.GenerateAccessToken(user);
                var refreshToken = _jwtService.GenerateRefreshToken();

                // Save refresh token
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
                _userRepository.Update(user);
                await _userRepository.SaveChangesAsync();

                // Map response
                var userInfo = _mapper.Map<UserInfoResp>(user);
                var response = new RegisterResp
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    User = userInfo,
                    Message = "Đăng ký thành công"
                };

                return ApiResponse<RegisterResp>.SuccessResponse(response, "Đăng ký thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<RegisterResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<LoginResp>> LoginAsync(LoginReq request)
        {
            try
            {
                // Find user
                var user = await _userRepository.GetByEmailAsync(request.Email);
                if (user == null)
                {
                    return ApiResponse<LoginResp>.ErrorResponse(
                        ResponseCode.Unauthorized,
                        "Email hoặc mật khẩu không đúng"
                    );
                }

                // Check if user registered with Google
                if (user.AuthProvider == "Google" && string.IsNullOrEmpty(user.Password))
                {
                    return ApiResponse<LoginResp>.ErrorResponse(
                        ResponseCode.BadRequest,
                        "Tài khoản này được đăng ký bằng Google. Vui lòng đăng nhập bằng Google."
                    );
                }

                // Verify password
                if (string.IsNullOrEmpty(user.Password) || !_passwordHasher.VerifyPassword(request.Password, user.Password))
                {
                    return ApiResponse<LoginResp>.ErrorResponse(
                        ResponseCode.Unauthorized,
                        "Email hoặc mật khẩu không đúng"
                    );
                }

                // Check account status
                if (user.Status != UserStatusEnum.Active)
                {
                    return ApiResponse<LoginResp>.ErrorResponse(
                        ResponseCode.Forbidden,
                        "Tài khoản đã bị khóa hoặc vô hiệu hóa"
                    );
                }

                // Generate tokens
                var accessToken = _jwtService.GenerateAccessToken(user);
                var refreshToken = _jwtService.GenerateRefreshToken();

                // Save refresh token
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
                _userRepository.Update(user);
                await _userRepository.SaveChangesAsync();

                // Map response
                var userInfo = _mapper.Map<UserInfoResp>(user);
                var response = new LoginResp
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    User = userInfo,
                    Message = "Đăng nhập thành công"
                };

                return ApiResponse<LoginResp>.SuccessResponse(response, "Đăng nhập thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<LoginResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<LoginResp>> GoogleLoginAsync(GoogleLoginReq request)
        {
            try
            {
                // Validate Google ID Token
                var googleUser = await _googleAuthService.ValidateGoogleTokenAsync(request.IdToken);
                if (googleUser == null)
                {
                    return ApiResponse<LoginResp>.ErrorResponse(
                        ResponseCode.Unauthorized,
                        "Google ID Token không hợp lệ"
                    );
                }

                // Find existing user by GoogleId or Email
                var user = await _userRepository.GetByGoogleIdAsync(googleUser.GoogleId);
                
                if (user == null)
                {
                    // Check if email exists with local account
                    user = await _userRepository.GetByEmailAsync(googleUser.Email);
                    
                    if (user != null)
                    {
                        // Link Google account to existing local account
                        if (user.AuthProvider == "Local")
                        {
                            user.GoogleId = googleUser.GoogleId;
                            user.AuthProvider = "Local,Google"; // Support both
                            if (string.IsNullOrEmpty(user.AvatarUrl))
                            {
                                user.AvatarUrl = googleUser.AvatarUrl;
                            }
                            _userRepository.Update(user);
                            await _userRepository.SaveChangesAsync();
                        }
                    }
                    else
                    {
                        // Create new user with Google account
                        user = new User
                        {
                            Email = googleUser.Email,
                            FullName = googleUser.FullName,
                            AvatarUrl = googleUser.AvatarUrl,
                            GoogleId = googleUser.GoogleId,
                            AuthProvider = "Google",
                            Role = UserRoleEnum.User,
                            Status = UserStatusEnum.Active,
                            Password = null // No password for Google-only accounts
                        };

                        await _userRepository.AddAsync(user);
                        await _userRepository.SaveChangesAsync();
                    }
                }

                // Check account status
                if (user.Status != UserStatusEnum.Active)
                {
                    return ApiResponse<LoginResp>.ErrorResponse(
                        ResponseCode.Forbidden,
                        "Tài khoản đã bị khóa hoặc vô hiệu hóa"
                    );
                }

                // Generate tokens
                var accessToken = _jwtService.GenerateAccessToken(user);
                var refreshToken = _jwtService.GenerateRefreshToken();

                // Save refresh token
                user.RefreshToken = refreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
                _userRepository.Update(user);
                await _userRepository.SaveChangesAsync();

                // Map response
                var userInfo = _mapper.Map<UserInfoResp>(user);
                var response = new LoginResp
                {
                    AccessToken = accessToken,
                    RefreshToken = refreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    User = userInfo,
                    Message = "Đăng nhập bằng Google thành công"
                };

                return ApiResponse<LoginResp>.SuccessResponse(response, "Đăng nhập bằng Google thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<LoginResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<AuthResp>> RefreshTokenAsync(RefreshTokenReq request)
        {
            try
            {
                // Validate refresh token
                var principal = _jwtService.GetPrincipalFromExpiredToken(request.RefreshToken);
                if (principal == null)
                {
                    return ApiResponse<AuthResp>.ErrorResponse(
                        ResponseCode.Unauthorized,
                        "Refresh token không hợp lệ"
                    );
                }

                var email = principal.Identity?.Name;
                var user = await _userRepository.GetByEmailAsync(email);

                if (user == null || user.RefreshToken != request.RefreshToken || user.RefreshTokenExpiryTime <= DateTime.UtcNow)
                {
                    return ApiResponse<AuthResp>.ErrorResponse(
                        ResponseCode.Unauthorized,
                        "Refresh token không hợp lệ hoặc đã hết hạn"
                    );
                }

                // Generate new tokens
                var newAccessToken = _jwtService.GenerateAccessToken(user);
                var newRefreshToken = _jwtService.GenerateRefreshToken();

                // Update refresh token
                user.RefreshToken = newRefreshToken;
                user.RefreshTokenExpiryTime = DateTime.UtcNow.AddDays(7);
                _userRepository.Update(user);
                await _userRepository.SaveChangesAsync();

                // Map response
                var userInfo = _mapper.Map<UserInfoResp>(user);
                var response = new AuthResp
                {
                    AccessToken = newAccessToken,
                    RefreshToken = newRefreshToken,
                    ExpiresAt = DateTime.UtcNow.AddMinutes(60),
                    User = userInfo
                };

                return ApiResponse<AuthResp>.SuccessResponse(response, "Làm mới token thành công");
            }
            catch (Exception ex)
            {
                return ApiResponse<AuthResp>.ErrorResponse(
                    ResponseCode.InternalError,
                    $"Lỗi: {ex.Message}"
                );
            }
        }

        public async Task<ApiResponse<bool>> LogoutAsync()
        {
            try
            {
                // Implement logout logic (invalidate tokens, clear session, etc.)
                // For JWT, typically handled on client side by removing tokens
                // But we can clear refresh token from database

                return ApiResponse<bool>.SuccessResponse(true, "Đăng xuất thành công");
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
