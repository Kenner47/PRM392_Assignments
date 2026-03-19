using ApplicationLayer.DTOs.Request.Payments.Momo;
using ApplicationLayer.DTOs.Response.Payments.Momo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplicationLayer.Services.Payments
{
    public interface IMomoPaymentService
    {
        Task<MomoCreatePaymentResponseDto> CreatePaymentAsync(MomoCreatePaymentRequestDto dto);
    }
}
