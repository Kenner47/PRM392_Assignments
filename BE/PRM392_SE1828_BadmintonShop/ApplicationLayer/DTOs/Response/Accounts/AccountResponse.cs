using System;
using static DomainLayer.Enums.GeneralEnum;

namespace ApplicationLayer.DTOs.Response.Accounts
{
    public class UserProfileResp
    {
        public Guid Id { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? AvatarUrl { get; set; }
        public UserRoleEnum Role { get; set; }
        public string RoleDisplay { get; set; }
        public UserStatusEnum Status { get; set; }
        public string StatusDisplay { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
