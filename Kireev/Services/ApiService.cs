using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using Kireev.Models;
namespace Kireev.Services
{
    public class ApiService
    {
        private const string BaseUrl = "https://cl621453.tw1.ru/Kireev/";
        private readonly HttpClient _httpClient;
        public ApiService()
        {
            _httpClient = new HttpClient();
        }
        public async Task<(bool Success, User User, string Message)> LoginAsync(string username, string password)
        {
            try
            {
                var loginData = new { username = username, password = password };
                var json = JsonSerializer.Serialize(loginData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(BaseUrl + "login.php", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                responseJson = responseJson.Trim();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<LoginResponse>(responseJson, options);
                if (result != null && result.Success && result.User != null)
                {
                    return (true, result.User, "");
                }
                else if (result != null)
                {
                    return (false, null, result.Message);
                }
                else
                {
                    return (false, null, "Ошибка сервера: " + responseJson);
                }
            }
            catch (Exception ex)
            {
                return (false, null, "Ошибка: " + ex.Message);
            }
        }
        public async Task<(bool Success, string Message)> RegisterAsync(string username, string password, string fullName, string phone, string email)
        {
            try
            {
                var registerData = new { username = username, password = password, full_name = fullName, phone = phone, email = email };
                var json = JsonSerializer.Serialize(registerData);
                var content = new StringContent(json, Encoding.UTF8, "application/json");
                var response = await _httpClient.PostAsync(BaseUrl + "register.php", content);
                var responseJson = await response.Content.ReadAsStringAsync();
                responseJson = responseJson.Trim();
                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var result = JsonSerializer.Deserialize<RegisterResponse>(responseJson, options);
                if (result != null)
                {
                    return (result.Success, result.Message);
                }
                else
                {
                    return (false, "Ошибка сервера");
                }
            }
            catch (Exception ex)
            {
                return (false, "Ошибка: " + ex.Message);
            }
        }
        private class LoginResponse
        {
            public bool Success { get; set; }
            public User User { get; set; }
            public string Message { get; set; }
        }
        private class RegisterResponse
        {
            public bool Success { get; set; }
            public string Message { get; set; }
        }
    }
}