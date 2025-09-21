using SchoolConnect.Mobile.DTOs;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace SchoolConnect.Mobile.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _serializerOptions;

        public AuthService(HttpClient httpClient)
        {
            _httpClient = httpClient;
            _serializerOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        }

        public async Task<string> LoginAsync(string email, string password)
        {
            // !!! THAY THẾ ĐỊA CHỈ IP VÀ PORT CỦA BẠN VÀO ĐÂY !!!
            //var baseUri = new Uri("https://192.168.1.10:7123");
            var baseUri = new Uri("https://192.168.1.80:7098");
            //var baseUri = new Uri("https://192.168.1.20:7098");
            var requestUri = new Uri(baseUri, "/api/accounts/login");

            var loginData = new { email, password };

            try
            {
                var response = await _httpClient.PostAsJsonAsync(requestUri, loginData);

                if (response.IsSuccessStatusCode)
                {
                    var content = await response.Content.ReadAsStringAsync();
                    var loginResponse = JsonSerializer.Deserialize<LoginResponseDto>(content, _serializerOptions);
                    return loginResponse?.Token;
                }
            }
            catch (Exception ex)
            {
                // Ghi lỗi ra cửa sổ Output để dễ dàng debug
                System.Diagnostics.Debug.WriteLine($"[AuthService] Lỗi Đăng nhập: {ex.Message}");
            }

            return null;
        }
    }
}
