using NotificationService.DTO;
using System.Text.Json;
using System.Text;

namespace NotificationService.Service
{
    public class PaymentService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiGatewayUrl;
        public PaymentService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiGatewayUrl = config["ServiceUrls:ApiGateway"];

        }

        public async Task<string> AddPayment(PaymentDTO data)
        {
            // Serialize the DTO to JSON
            var json = JsonSerializer.Serialize(data);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync($"{_apiGatewayUrl}/Payment/InsertPayment", content);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadAsStringAsync();
        }
    }
}
