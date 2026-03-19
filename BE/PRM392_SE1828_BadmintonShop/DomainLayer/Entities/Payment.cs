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
    public class Payment : BaseEntity
    {
        public Guid OrderId { get; set; }

        [Required]
        [StringLength(100)]
        public string TransactionId { get; set; }

        public PaymentMethod PaymentMethod { get; set; }

        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;

        [Column(TypeName = "decimal(10,2)")]
        public decimal Amount { get; set; }

        public DateTime? PaidAt { get; set; }

        public string ResponseData { get; set; }

        public string Notes { get; set; }

        // Navigation properties
        public virtual Order Order { get; set; }
    }
}
