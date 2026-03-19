using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities
{
    public class Address : BaseEntity
    {
        public Guid UserId { get; set; }

        [Required]
        [StringLength(100)]
        public string RecipientName { get; set; }

        [Required]
        [StringLength(20)]
        public string Phone { get; set; }

        [Required]
        [StringLength(100)]
        public string Province { get; set; }

        [Required]
        [StringLength(100)]
        public string District { get; set; }

        [Required]
        [StringLength(100)]
        public string Ward { get; set; }

        [Required]
        public string DetailAddress { get; set; }

        public bool IsDefault { get; set; } = false;

        // Navigation properties
        public virtual User User { get; set; }
    }
}
