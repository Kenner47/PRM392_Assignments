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
    /// L?ch s? bi?n ??ng kho (nh?p, xu?t, ?i?u ch?nh)
    /// </summary>
    public class StockHistory : BaseEntity
    {
        public Guid ProductVariantId { get; set; }

        public StockTransactionType TransactionType { get; set; }

        /// <summary>
        /// S? l??ng thay ??i (+ nh?p, - xu?t)
        /// </summary>
        public int QuantityChange { get; set; }

        /// <summary>
        /// S? l??ng t?n kho tr??c khi thay ??i
        /// </summary>
        public int StockBefore { get; set; }

        /// <summary>
        /// S? l??ng t?n kho sau khi thay ??i
        /// </summary>
        public int StockAfter { get; set; }

        /// <summary>
        /// Mã tham chi?u (ImportCode, OrderCode...)
        /// </summary>
        [StringLength(50)]
        public string ReferenceCode { get; set; }

        /// <summary>
        /// ID tham chi?u (StockImportId, OrderId...)
        /// </summary>
        public Guid? ReferenceId { get; set; }

        public Guid? CreatedByUserId { get; set; }

        [StringLength(500)]
        public string Note { get; set; }

        // Navigation properties
        public virtual ProductVariant ProductVariant { get; set; }
        public virtual User CreatedByUser { get; set; }
    }
}
