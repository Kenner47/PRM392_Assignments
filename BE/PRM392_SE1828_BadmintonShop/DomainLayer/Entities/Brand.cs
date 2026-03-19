using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities
{
    public class Brand : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string BrandName { get; set; }

        [StringLength(100)]
        public string Slug { get; set; }

        public string Description { get; set; }

        public string LogoUrl { get; set; }

        [StringLength(50)]
        public string Country { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
