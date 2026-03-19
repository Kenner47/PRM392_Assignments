using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.DTOs.Request.Addresses
{
    public class CreateAddressReq
    {
        [Required(ErrorMessage = "Tên ng??i nh?n là b?t bu?c")]
        [StringLength(100)]
        public string RecipientName { get; set; }

        [Required(ErrorMessage = "S? ?i?n tho?i là b?t bu?c")]
        [StringLength(20)]
        [Phone]
        public string Phone { get; set; }

        [Required(ErrorMessage = "T?nh/Thành ph? là b?t bu?c")]
        [StringLength(100)]
        public string Province { get; set; }

        [Required(ErrorMessage = "Qu?n/Huy?n là b?t bu?c")]
        [StringLength(100)]
        public string District { get; set; }

        [Required(ErrorMessage = "Ph??ng/Xã là b?t bu?c")]
        [StringLength(100)]
        public string Ward { get; set; }

        [Required(ErrorMessage = "??a ch? chi ti?t là b?t bu?c")]
        public string DetailAddress { get; set; }

        public bool IsDefault { get; set; } = false;
    }

    public class UpdateAddressReq
    {
        [Required]
        public Guid Id { get; set; }

        [Required(ErrorMessage = "Tên ng??i nh?n là b?t bu?c")]
        [StringLength(100)]
        public string RecipientName { get; set; }

        [Required(ErrorMessage = "S? ?i?n tho?i là b?t bu?c")]
        [StringLength(20)]
        [Phone]
        public string Phone { get; set; }

        [Required(ErrorMessage = "T?nh/Thành ph? là b?t bu?c")]
        [StringLength(100)]
        public string Province { get; set; }

        [Required(ErrorMessage = "Qu?n/Huy?n là b?t bu?c")]
        [StringLength(100)]
        public string District { get; set; }

        [Required(ErrorMessage = "Ph??ng/Xã là b?t bu?c")]
        [StringLength(100)]
        public string Ward { get; set; }

        [Required(ErrorMessage = "??a ch? chi ti?t là b?t bu?c")]
        public string DetailAddress { get; set; }

        public bool IsDefault { get; set; }
    }
}
