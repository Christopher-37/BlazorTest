using BlazorTest.Shared.Models;
using System.Net.Http.Json;
using ClientModel = BlazorTest.Shared.Models.Client;

namespace BlazorTest.Client.Services
{
    public class ClientApiService
    {
        private readonly HttpClient _httpClient;

        public ClientApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<ClientModel>> GetClientsAsync()
        {
            try
            {
                var clients = await _httpClient.GetFromJsonAsync<List<ClientModel>>("api/client");
                return clients ?? new List<ClientModel>();
            }
            catch (HttpRequestException ex)
            {
                // Log error in real app
                Console.WriteLine($"Error fetching clients: {ex.Message}");
                return new List<ClientModel>();
            }
        }

        public async Task<ClientModel?> GetClientByIdAsync(int id)
        {
            try
            {
                return await _httpClient.GetFromJsonAsync<ClientModel>($"api/client/{id}");
            }
            catch (HttpRequestException)
            {
                return null;
            }
        }

        public async Task<ClientModel?> CreateClientAsync(ClientModel client)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/client", client);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ClientModel>();
                }
                return null;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error creating client: {ex.Message}");
                return null;
            }
        }

        public async Task<ClientModel?> UpdateClientAsync(ClientModel client)
        {
            try
            {
                var response = await _httpClient.PutAsJsonAsync($"api/client/{client.Id}", client);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadFromJsonAsync<ClientModel>();
                }
                return null;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error updating client: {ex.Message}");
                return null;
            }
        }

        public async Task<bool> DeleteClientAsync(int id)
        {
            try
            {
                var response = await _httpClient.DeleteAsync($"api/client/{id}");
                return response.IsSuccessStatusCode;
            }
            catch (HttpRequestException ex)
            {
                Console.WriteLine($"Error deleting client: {ex.Message}");
                return false;
            }
        }
    }
}
