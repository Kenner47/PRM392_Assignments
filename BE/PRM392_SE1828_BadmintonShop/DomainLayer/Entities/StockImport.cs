using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static DomainLayer.Enums.GeneralEnum;

namespace DomainLayer.Entities
{
    /// <summary>
    /// Phiếu nhập kho
    /// </summary>
    public class StockImport : BaseEntity
    {
        [Required]
        [StringLength(50)]
        public string ImportCode { get; set; }

        // ID nhà cung cấp (User có Role = Supplier)
        public Guid SupplierId { get; set; }

        // ID người tạo phiếu (Admin/Staff)
        public Guid CreatedByUserId { get; set; }

        public DateTime ImportDate { get; set; } = DateTime.UtcNow;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalAmount { get; set; }

        public StockImportStatus Status { get; set; } = StockImportStatus.Pending;

        [StringLength(500)]
        public string Note { get; set; }

        // Navigation properties
        public virtual User Supplier { get; set; }
        public virtual User CreatedByUser { get; set; }
        public virtual ICollection<StockImportDetail> StockImportDetails { get; set; }
    }
}
