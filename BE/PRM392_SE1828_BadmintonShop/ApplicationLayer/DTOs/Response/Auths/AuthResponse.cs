using System;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.DTOs.Response.Auths
{
    public class AuthResp
    {
        public string AccessToken { get; set; }
        public string RefreshToken { get; set; }
        public DateTime ExpiresAt { get; set; }
        public UserInfoResp User { get; set; }
    }

    public class UserInfoResp
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string? Phone { get; set; }
        public string? AvatarUrl { get; set; }
        public UserRoleEnum Role { get; set; }
        public string RoleDisplay { get; set; }
        public UserStatusEnum Status { get; set; }
        public string StatusDisplay { get; set; }
    }

    public class LoginResp : AuthResp
    {
        public string Message { get; set; }
    }

    public class RegisterResp : AuthResp
    {
        public string Message { get; set; }
    }
}
