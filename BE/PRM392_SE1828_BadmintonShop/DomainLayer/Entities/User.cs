using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DomainLayer.Enums;
using static DomainLayer.Enums.GeneralEnum;

namespace DomainLayer.Entities
{
    public class User : BaseEntity
    {
        [Required]
        [StringLength(100)]
        [EmailAddress]
        public string Email { get; set; }

        [StringLength(255)]
        public string? Password { get; set; }

        [Required]
        [StringLength(100)]
        public string FullName { get; set; }

        [StringLength(20)]
        public string? Phone { get; set; }

        public string? Address { get; set; }

        public string? AvatarUrl { get; set; }

        [Required]
        public UserRoleEnum Role { get; set; } = UserRoleEnum.User;

        [Required]
        public UserStatusEnum Status { get; set; } = UserStatusEnum.Active;

        // Refresh Token properties
        public string? RefreshToken { get; set; }
        public DateTime? RefreshTokenExpiryTime { get; set; }

        // Google Auth properties
        [StringLength(255)]
        public string? GoogleId { get; set; }

        // Loại đăng nhập: Local, Google
        [StringLength(20)]
        public string AuthProvider { get; set; } = "Local";

        // Supplier-specific fields (chỉ dùng khi Role = Supplier)
        [StringLength(200)]
        public string? CompanyName { get; set; }

        [StringLength(20)]
        public string? TaxCode { get; set; }

        [StringLength(100)]
        public string? ContactPerson { get; set; }

        // Navigation properties
        public virtual ICollection<Order> Orders { get; set; }
        public virtual ICollection<Address> Addresses { get; set; }
        public virtual ICollection<Review> Reviews { get; set; }
        public virtual Cart Cart { get; set; }
        
        // Phiếu nhập do User tạo (Admin/Staff tạo phiếu)
        public virtual ICollection<StockImport> CreatedStockImports { get; set; }
        
        // Phiếu nhập từ nhà cung cấp này (khi Role = Supplier)
        public virtual ICollection<StockImport> SupplierStockImports { get; set; }
        
        public virtual ICollection<StockHistory> StockHistories { get; set; }
    }
}
