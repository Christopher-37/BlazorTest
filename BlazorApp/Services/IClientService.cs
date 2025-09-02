
using BlazorTest.Entities;

namespace BlazorTest.Services;

public interface IClientService
{
    public List<Client> GetClients();
    public Client? GetClientById(int id);
    public void AddClient(Client client);
    public void UpdateClient(Client client);
    public void DeleteClient(int id);
}