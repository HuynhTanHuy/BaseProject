using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Net;
using System.Net.Sockets;

namespace MDM.BVCR.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IpInfoController : ControllerBase
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public IpInfoController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var ip = HttpContext.Connection.RemoteIpAddress;
            string ipString = ip?.ToString() ?? "Unknown";

            var result = new IpInfoModel
            {
                IPv6 = ipString,
                client_ip_address = ipString,
                country_name = "Unknown",
                state = "Unknown"
            };

            // Nếu là IPv6 mapped IPv4 thì ánh xạ sang IPv4
            if (ip != null &&
                ip.AddressFamily == AddressFamily.InterNetworkV6 &&
                IpAddressHelper.IsIPv4MappedToIPv6(ip))
            {
                result.client_ip_address = ip.MapToIPv4().ToString();
            }

            try
            {
                var client = _httpClientFactory.CreateClient();
                var geoResponse = await client.GetAsync("https://geolocation-db.com/json/");
                if (geoResponse.IsSuccessStatusCode)
                {
                    var content = await geoResponse.Content.ReadAsStringAsync();
                    var geo = JsonConvert.DeserializeObject<IpInfoModel>(content);

                    result.country_code = geo.country_code;
                    result.country_name = geo.country_name;
                    result.city = geo.city;
                    result.postal = geo.postal;
                    result.latitude = geo.latitude;
                    result.longitude = geo.longitude;
                    result.state = geo.state;
                    result.IPv4 = geo.IPv4;
                    result.IPv6 = geo.IPv6;
                    result.client_ip_address = geo.client_ip_address;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Geo IP lookup error: " + ex.Message);
            }

            return Ok(result);
        }

        public class IpInfoModel
        {
            public string country_code { get; set; }
            public string country_name { get; set; }
            public string city { get; set; }
            public string postal { get; set; }
            public double? latitude { get; set; }
            public double? longitude { get; set; }
            public string IPv4 { get; set; }
            public string IPv6 { get; set; }
            public string state { get; set; }
            public string client_ip_address { get; set; }
        }

        // 👇 Extension nội bộ: kiểm tra IPv6-mapped IPv4
        public static class IpAddressHelper
        {
            public static bool IsIPv4MappedToIPv6(IPAddress address)
            {
                if (address == null || address.AddressFamily != AddressFamily.InterNetworkV6)
                    return false;

                var bytes = address.GetAddressBytes();
                return bytes.Length == 16 &&
                       bytes[0] == 0x00 && bytes[1] == 0x00 && bytes[2] == 0x00 && bytes[3] == 0x00 &&
                       bytes[4] == 0x00 && bytes[5] == 0x00 && bytes[6] == 0x00 && bytes[7] == 0x00 &&
                       bytes[8] == 0x00 && bytes[9] == 0x00 && bytes[10] == 0xff && bytes[11] == 0xff;
            }
        }
    }
}
