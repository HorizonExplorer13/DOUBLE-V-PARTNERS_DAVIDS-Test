using Double_V_Partner_Facturacion.DTOs.Client;

namespace Double_V_Partner_Facturacion.IRepositories
{
    public interface IClientRepository
    {
        Task CreateClient(ClientCreateRequestDTO client);
        Task DeleteClientAsync(int clientId);
        Task<IEnumerable<GetCLientsDTO>> GetClients();
        Task<GetCLientsDTO> GetClinetByDoc(string Doc);
        Task UpdateClientAsync(int clientId, ClientUpdateRequestDTO client);
    }
}
