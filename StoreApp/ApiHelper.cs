using Newtonsoft.Json;
using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace StoreApp
{
    public static class ApiHelper
    {
        private static readonly HttpClient _httpClient = new HttpClient(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (sender, cert, chain, sslPolicyErrors) => true
        });

        private static string _baseUrl = "http://localhost:5290/api/";

        public static void SetBaseUrl(string url) => _baseUrl = url;

        public static async Task<T> GetAsync<T>(string endpoint)
        {
            var response = await _httpClient.GetAsync(_baseUrl + endpoint);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка API: {response.StatusCode}\n{error}");
            }
            var json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(json);
        }

        public static async Task<T> PostAsync<T>(string endpoint, T item)
        {
            var json = JsonConvert.SerializeObject(item);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync(_baseUrl + endpoint, content);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка добавления: {response.StatusCode}\n{error}");
            }
            var responseJson = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<T>(responseJson);
        }

        public static async Task PutAsync<T>(string endpoint, int id, T item)
        {
            var json = JsonConvert.SerializeObject(item);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}{endpoint}/{id}", content);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка обновления: {response.StatusCode}\n{error}");
            }
        }

        public static async Task DeleteAsync(string endpoint, int id)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}{endpoint}/{id}");
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка удаления: {response.StatusCode}\n{error}");
            }
        }

        public static async Task DeleteCompositeAsync(string endpoint, string compositeId)
        {
            var response = await _httpClient.DeleteAsync($"{_baseUrl}{endpoint}/{compositeId}");
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка удаления: {response.StatusCode}\n{error}");
            }
        }

        public static async Task PutCompositeAsync<T>(string endpoint, string compositeId, T item)
        {
            var json = JsonConvert.SerializeObject(item);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            var response = await _httpClient.PutAsync($"{_baseUrl}{endpoint}/{compositeId}", content);
            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new Exception($"Ошибка обновления: {response.StatusCode}\n{error}");
            }
        }

        public static async Task<dynamic> LoginAsync(string login, string password)
        {
            var request = new { Login = login, Password = password };
            var json = JsonConvert.SerializeObject(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            string fullUrl = _baseUrl + "Users/login";
            MessageBox.Show($"Запрос к: {fullUrl}");  // ← добавить

            var response = await _httpClient.PostAsync(fullUrl, content);

            // Получаем тело ответа для диагностики
            var responseBody = await response.Content.ReadAsStringAsync();
            MessageBox.Show($"Статус: {response.StatusCode}\nТело: {responseBody}");

            if (!response.IsSuccessStatusCode)
                return null;

            return JsonConvert.DeserializeObject<dynamic>(responseBody);
        }
    }
}