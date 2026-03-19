using ApplicationLayer.DTOs;
using ApplicationLayer.DTOs.Request.Accounts;
using ApplicationLayer.DTOs.Response.Accounts;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Accounts
{
    public interface IAccountService
    {
        Task<ApiResponse<UserProfileResp>> GetProfileAsync();
        Task<ApiResponse<UserProfileResp>> UpdateProfileAsync(UpdateProfileReq request);
        Task<ApiResponse<bool>> ChangePasswordAsync(ChangePasswordReq request);
    }
}
