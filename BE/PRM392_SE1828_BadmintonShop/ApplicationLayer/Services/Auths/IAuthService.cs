using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Auths;
using ApplicationLayer.DTOs.Response.Auths;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Auths
{
    public interface IAuthService
    {
        Task<ApiResponse<RegisterResp>> RegisterAsync(RegisterReq request);
        Task<ApiResponse<LoginResp>> LoginAsync(LoginReq request);
        Task<ApiResponse<LoginResp>> GoogleLoginAsync(GoogleLoginReq request);
        Task<ApiResponse<AuthResp>> RefreshTokenAsync(RefreshTokenReq request);
        Task<ApiResponse<bool>> LogoutAsync();
    }
}
