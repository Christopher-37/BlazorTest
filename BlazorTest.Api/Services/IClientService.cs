using BlazorTest.Shared.Models;

namespace BlazorTest.Api.Services
{
    public interface IClientService
    {
        Task<List<Client>> GetClientsAsync();
        Task<Client?> GetClientByIdAsync(int id);
        Task<Client> AddClientAsync(Client client);
        Task<Client> UpdateClientAsync(Client client);
        Task<bool> DeleteClientAsync(int id);
    }
}
