using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InfrastructureLayer.Core.Payments
{
    public class MomoOptions
    {
        public string ApiUrl { get; set; } = "";
        public string PartnerCode { get; set; } = "";
        public string AccessKey { get; set; } = "";
        public string SecretKey { get; set; } = "";
        public string RedirectUrl { get; set; } = "";
        public string IpnUrl { get; set; } = "";
    }
}
