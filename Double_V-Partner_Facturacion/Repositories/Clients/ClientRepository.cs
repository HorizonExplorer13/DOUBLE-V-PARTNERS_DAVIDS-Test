using Double_V_Partner_Facturacion.AuxTools.ResultTool;
using Double_V_Partner_Facturacion.DTOs.Client;
using Double_V_Partner_Facturacion.IRepositories;
using Double_V_Partner_Facturacion.POCOs;
using System.Data;
using System.Data.SqlClient;
using System.Net;

namespace Double_V_Partner_Facturacion.Repositories.Clients
{
    public class ClientRepository : IClientRepository
    {
        private readonly string _connectionString;

        public ClientRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<IEnumerable<GetCLientsDTO>> GetClients() {
            var clients = new List<GetCLientsDTO>();
            using (var connection = new SqlConnection(_connectionString))
            {
                using (var command = new SqlCommand("spGetClientList", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    await connection.OpenAsync();
                    using (var reader = command.ExecuteReader())
                    {
                        while (await reader.ReadAsync())
                        {
                            clients.Add(new GetCLientsDTO
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Surname = reader.GetString(reader.GetOrdinal("Surname")),
                                Doc = reader.GetString(reader.GetOrdinal("Doc"))
                            });
                        }
                    }
                }
            }
            return clients;
        }

        public async Task<GetCLientsDTO> GetClinetByDoc(string Doc)
        {
            var client = new GetCLientsDTO();
            using (var connection = new SqlConnection(_connectionString))
            {

                using (var command = new SqlCommand("spGetByDoc", connection))
                {
                    command.CommandType = System.Data.CommandType.StoredProcedure;
                    await connection.OpenAsync();
                    using (var reader = command.ExecuteReader())
                    {
                        while (await reader.ReadAsync())
                        {
                            client = new GetCLientsDTO
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                Name = reader.GetString(reader.GetOrdinal("Name")),
                                Surname = reader.GetString(reader.GetOrdinal("Surname")),
                                Doc = reader.GetString(reader.GetOrdinal("Doc"))
                            };
                        }
                    }
                }
            }
            return client;
        }

        public async Task CreateClient(ClientCreateRequestDTO client)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    using (var command = new SqlCommand("spCreateClient", connection, transaction)) 
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Name", client.Name);
                        command.Parameters.AddWithValue("@Surname", client.Surname);
                        command.Parameters.AddWithValue("@Doc",client.Doc);

                        var rowsAffected = await command.ExecuteNonQueryAsync();
                        transaction.Commit();
                    }
                }
                catch (SqlException ex)
                {                   
                    transaction.Rollback();

                    if (ex.Number == 2627 || ex.Number == 2601) 
                    {
                      throw new ConflictException("Ya existe un cliente con ese Documento.");
                    }

                    throw new InternalServerException("Ocurrió un error en la base de datos.", ex);
                }
                catch (Exception ex)
                {
                    
                    transaction.Rollback();
                    throw new InternalServerException("Ocurrió un error interno en el servidor.", ex);
                }
            }
        }

        public async Task UpdateClientAsync(int clientId,ClientUpdateRequestDTO client)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using (var command = new SqlCommand("spUpdateClient", connection, transaction))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;


                        command.Parameters.AddWithValue("@ClientId", clientId);
                        command.Parameters.AddWithValue("@Name", client.Name);
                        command.Parameters.AddWithValue("@Surname", client.Surname);
                        var rows = command.Parameters.Add("@RowsAffected", SqlDbType.Int);

                        rows.Direction = ParameterDirection.Output;
                        await command.ExecuteNonQueryAsync();
                        var rowsAffected = (int)rows.Value;
                        if (rowsAffected > 0)
                        {
                            transaction.Commit();
                        }
                        else
                        {
                            transaction.Rollback();
                            throw new NotFoundException($"Client with Id {clientId} not found.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    transaction.Rollback();

                    throw new InternalServerException("An error occurred while updating the client.", ex);
                }
                catch (Exception)
                {
                    transaction.Rollback();
                }
            }
        }


        public async Task DeleteClientAsync(int clientId)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using (var command = new SqlCommand("spDeleteClient", connection, transaction))
                    {
                        command.CommandType = System.Data.CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@ClientId", clientId);

                        var rowsAffected = await command.ExecuteNonQueryAsync();

                        if (rowsAffected > 0)
                        {
                            transaction.Commit();
                        }
                        else
                        {
                            transaction.Rollback();
                            throw new NotFoundException($"Client with Id {clientId} not found.");
                        }
                    }
                }
                catch (SqlException ex)
                {
                    transaction.Rollback();

                    if (ex.Number == 50001)
                    {
                        throw new ConflictException("Cannot delete client. The record is in use by other entities.");
                    }
                    throw new InternalServerException("An error occurred while deleting the client.", ex);
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

    }
}
