using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities
{
    public class ProductVariant : BaseEntity
    {
        public Guid ProductId { get; set; }

        [StringLength(50)]
        public string Sku { get; set; }

        [StringLength(20)]
        public string Size { get; set; }

        [StringLength(50)]
        public string Color { get; set; }

        [StringLength(20)]
        public string Weight { get; set; }

        [StringLength(10)]
        public string GripSize { get; set; }

        [StringLength(20)]
        public string StringTension { get; set; }

        [StringLength(10)]
        public string Speed { get; set; }

        [StringLength(100)]
        public string Material { get; set; }

        [Column(TypeName = "decimal(10,2)")]
        public decimal PriceAdjustment { get; set; } = 0;

        public int StockQuantity { get; set; } = 0;

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual Product Product { get; set; }
        public virtual ICollection<StockImportDetail> StockImportDetails { get; set; }
        public virtual ICollection<StockHistory> StockHistories { get; set; }
    }
}
