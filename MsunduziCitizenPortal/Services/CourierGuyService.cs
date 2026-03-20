using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace Herbal_Tea_Blends.Services
{
    public class CourierGuyService
    {
        private readonly HttpClient _httpClient;
        private readonly string _baseUrl = "https://api.shiplogic.com/v2/rates";  // Use sandbox API URL
        private readonly string _bearerToken = "a601d99c75fc4c64b5a64288f97d52b4";  // Replace with your Bearer token

        public CourierGuyService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Get rates from the Courier Guy API
        public async Task<string> GetRatesAsync(object collectionAddress, object deliveryAddress, object parcels)
        {
            // API request body setup (you would typically build this dynamically based on user input)
            var requestBody = new
            {
                collection_address = collectionAddress,
                delivery_address = deliveryAddress,
                parcels = parcels,
                declared_value = 1500, // Example, you can adjust this
                collection_min_date = "2025-01-31", // Update with the correct date
                delivery_min_date = "2025-01-31"  // Update with the correct date
            };

            // Serialize the request body to JSON
            var content = new StringContent(JsonConvert.SerializeObject(requestBody), Encoding.UTF8, "application/json");

            // Add the Bearer token to the Authorization header
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _bearerToken);

            // Send the POST request
            var response = await _httpClient.PostAsync(_baseUrl, content);

            // Check if the request was successful
            if (response.IsSuccessStatusCode)
            {
                return await response.Content.ReadAsStringAsync();
            }

            // Handle failure (return an error message, log it, etc.)
            return $"Error: {response.StatusCode}";
        }
    }
}
