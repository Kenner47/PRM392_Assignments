using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities
{
    /// <summary>
    /// Chi ti?t phi?u nh?p kho
    /// </summary>
    public class StockImportDetail : BaseEntity
    {
        public Guid StockImportId { get; set; }

        public Guid ProductVariantId { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal TotalPrice { get; set; }

        [StringLength(200)]
        public string Note { get; set; }

        // Navigation properties
        public virtual StockImport StockImport { get; set; }
        public virtual ProductVariant ProductVariant { get; set; }
    }
}
