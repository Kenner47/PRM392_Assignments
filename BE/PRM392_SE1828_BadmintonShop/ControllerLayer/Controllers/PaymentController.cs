using ApplicationLayer.DTOs.Request.Payments.Momo;
using ApplicationLayer.Services.Payments;
using Microsoft.AspNetCore.Mvc;

namespace ControllerLayer.Controllers;

[ApiController]
[Route("api/payments/momo")]
public class PaymentsController : ControllerBase
{
    private readonly IMomoPaymentService _momo;

    public PaymentsController(IMomoPaymentService momo)
    {
        _momo = momo;
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] MomoCreatePaymentRequestDto dto)
    {
        var result = await _momo.CreatePaymentAsync(dto);
        return Ok(result);
    }

    // tạm để test redirect (optional)
    [HttpGet("/payment-return")]
    public IActionResult Return() =>
        Ok(Request.Query.ToDictionary(x => x.Key, x => x.Value.ToString()));

    // tạm để MoMo call IPN (optional)
    [HttpPost("ipn")]
    public IActionResult Ipn([FromBody] object payload)
    {
        Console.WriteLine(payload);
        return NoContent();
    }
}