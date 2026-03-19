using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities
{
    public class ProductImage : BaseEntity
    {
        public Guid ProductId { get; set; }

        [Required]
        public string ImageUrl { get; set; }

        [StringLength(500)]
        public string AltText { get; set; }

        public int DisplayOrder { get; set; } = 0;

        public bool IsPrimary { get; set; } = false;

        // Navigation properties
        public virtual Product Product { get; set; }
    }
}
