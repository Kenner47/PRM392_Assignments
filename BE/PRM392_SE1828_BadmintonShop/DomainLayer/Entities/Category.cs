using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DomainLayer.Entities
{
    public class Category : BaseEntity
    {
        [Required]
        [StringLength(100)]
        public string CategoryName { get; set; }

        [StringLength(100)]
        public string Slug { get; set; }

        public string Description { get; set; }

        public string ImageUrl { get; set; }
    }
}
