using BlazorTest.Shared.Models;

namespace BlazorTest.Api.Services
{
    public class ClientService : IClientService
    {
        private readonly List<Client> _clients = new();

        public ClientService()
        {
            // Mock data for demonstration
            _clients.Add(new Client { Id = 1, Name = "John Doe", Email = "john@example.com", Phone = "123-456-7890" });
            _clients.Add(new Client { Id = 2, Name = "Jane Smith", Email = "jane@example.com", Phone = "987-654-3210" });
        }

        public Task<List<Client>> GetClientsAsync()
        {
            return Task.FromResult(_clients.ToList());
        }

        public Task<Client?> GetClientByIdAsync(int id)
        {
            var client = _clients.FirstOrDefault(c => c.Id == id);
            return Task.FromResult(client);
        }

        public Task<Client> AddClientAsync(Client client)
        {
            client.Id = _clients.Count > 0 ? _clients.Max(c => c.Id) + 1 : 1;
            _clients.Add(client);
            return Task.FromResult(client);
        }

        public Task<Client> UpdateClientAsync(Client client)
        {
            var existingClient = _clients.FirstOrDefault(c => c.Id == client.Id);
            if (existingClient != null)
            {
                existingClient.Name = client.Name;
                existingClient.Email = client.Email;
                existingClient.Phone = client.Phone;
            }
            return Task.FromResult(client);
        }

        public Task<bool> DeleteClientAsync(int id)
        {
            var client = _clients.FirstOrDefault(c => c.Id == id);
            if (client != null)
            {
                _clients.Remove(client);
                return Task.FromResult(true);
            }
            return Task.FromResult(false);
        }
    }
}
