using ApplicationLayer.DTOs.Request.Payments.Momo;
using ApplicationLayer.DTOs.Response.Payments.Momo;
using ApplicationLayer.Services.Payments;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace InfrastructureLayer.Core.Payments
{
    public class MomoPaymentService : IMomoPaymentService
    {
        private readonly HttpClient _http;
        private readonly MomoOptions _opt;

        private static readonly JsonSerializerOptions JsonOpts = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public MomoPaymentService(HttpClient http, IOptions<MomoOptions> opt)
        {
            _http = http;
            _opt = opt.Value;
        }

        public async Task<MomoCreatePaymentResponseDto> CreatePaymentAsync(MomoCreatePaymentRequestDto dto)
        {
            if (dto == null) return Fail(-1, "Body is required");
            if (string.IsNullOrWhiteSpace(dto.OrderId)) return Fail(-1, "OrderId is required");
            if (dto.Amount <= 0) return Fail(-1, "Amount must be > 0");

            var configError = ValidateConfig();
            if (configError != null) return Fail(-1, configError);

            var requestId = Guid.NewGuid().ToString("N");
            const string requestType = "captureWallet";
            var orderInfo = dto.OrderInfo ?? "Thanh toán MoMo";
            var extraData = dto.ExtraData ?? "";

            var raw =
                $"accessKey={_opt.AccessKey}" +
                $"&amount={dto.Amount}" +
                $"&extraData={extraData}" +
                $"&ipnUrl={_opt.IpnUrl}" +
                $"&orderId={dto.OrderId}" +
                $"&orderInfo={orderInfo}" +
                $"&partnerCode={_opt.PartnerCode}" +
                $"&redirectUrl={_opt.RedirectUrl}" +
                $"&requestId={requestId}" +
                $"&requestType={requestType}";

            var signature = MomoSignatureHelper.HmacSha256(raw, _opt.SecretKey);

            var body = new
            {
                partnerCode = _opt.PartnerCode,
                requestId,
                amount = dto.Amount,
                orderId = dto.OrderId,
                orderInfo,
                redirectUrl = _opt.RedirectUrl,
                ipnUrl = _opt.IpnUrl,
                requestType,
                extraData,
                signature,
                lang = "vi"
            };

            using var res = await _http.PostAsJsonAsync(_opt.ApiUrl, body);
            var momoRes = await res.Content.ReadFromJsonAsync<MomoCreateApiResponse>(JsonOpts);

            if (momoRes == null) return Fail(-1, "Empty response from MoMo");

            return new MomoCreatePaymentResponseDto
            {
                ResultCode = momoRes.resultCode,
                Message = momoRes.message ?? "",
                PayUrl = momoRes.payUrl,
                Deeplink = momoRes.deeplink,
                QrCodeUrl = momoRes.qrCodeUrl,
                RequestId = momoRes.requestId,
                OrderId = momoRes.orderId
            };
        }

        private string? ValidateConfig()
        {
            if (string.IsNullOrWhiteSpace(_opt.ApiUrl)) return "MomoAPI:ApiUrl is missing";
            if (string.IsNullOrWhiteSpace(_opt.PartnerCode)) return "MomoAPI:PartnerCode is missing";
            if (string.IsNullOrWhiteSpace(_opt.AccessKey)) return "MomoAPI:AccessKey is missing";
            if (string.IsNullOrWhiteSpace(_opt.SecretKey)) return "MomoAPI:SecretKey is missing";
            if (string.IsNullOrWhiteSpace(_opt.RedirectUrl)) return "MomoAPI:RedirectUrl is missing";
            if (string.IsNullOrWhiteSpace(_opt.IpnUrl)) return "MomoAPI:IpnUrl is missing";
            return null;
        }

        private static MomoCreatePaymentResponseDto Fail(int code, string message)
            => new() { ResultCode = code, Message = message };

        private class MomoCreateApiResponse
        {
            public string? requestId { get; set; }
            public string? orderId { get; set; }
            public string? message { get; set; }
            public int resultCode { get; set; }
            public string? payUrl { get; set; }
            public string? deeplink { get; set; }
            public string? qrCodeUrl { get; set; }
        }

    }
}
