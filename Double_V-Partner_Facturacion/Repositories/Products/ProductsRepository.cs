using Double_V_Partner_Facturacion.AuxTools.ResultTool;
using Double_V_Partner_Facturacion.DTOs.Client;
using Double_V_Partner_Facturacion.DTOs.Products;
using Double_V_Partner_Facturacion.IRepositories.Product;
using Double_V_Partner_Facturacion.POCOs;
using System.Data;
using System.Data.SqlClient;

namespace Double_V_Partner_Facturacion.Repositories.Products
{
    public class ProductsRepository : IProductRepository
    {
        private readonly string connectionString;

        public ProductsRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public async Task<IEnumerable<GetproductsDTO>> GetProductList()
        {
            var Products = new List<GetproductsDTO>();
            using (var connection = new SqlConnection(connectionString))
            {
                try
                {
                    using (var command = new SqlCommand("spGetAllProducts", connection))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        await connection.OpenAsync();
                        using (var reader = command.ExecuteReader())
                        {
                            while (await reader.ReadAsync())
                            {
                                Products.Add(new GetproductsDTO
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("Id")),
                                    Name = reader.GetString(reader.GetOrdinal("Name")),
                                    Description = reader.GetString(reader.GetOrdinal("Description")),
                                    Code = reader.GetString(reader.GetOrdinal("Code")),
                                    Price = (float)reader.GetDouble(reader.GetOrdinal("Price")),
                                    Img = reader.GetString(reader.GetOrdinal("Img")),

                                });
                            }
                        }
                    }
                }
                catch (Exception ex)
                {

                }
                
            }
                return Products;
        }

        public async Task CreateProduct(CreateProductRequest productRequest)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                SqlTransaction transaction = connection.BeginTransaction();
                try
                {
                    using (var command = new SqlCommand("spCreateProduct", connection, transaction))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@Name", productRequest.Name);
                        command.Parameters.AddWithValue("@Description", productRequest.Description);
                        command.Parameters.AddWithValue("@Code",productRequest.Code);
                        command.Parameters.AddWithValue("@Price", productRequest.Price);
                        command.Parameters.AddWithValue("@Img", productRequest.Img);

                        var rowsAffected = await command.ExecuteNonQueryAsync();
                        transaction.Commit();
                    }
                }
                catch (SqlException ex) {
                    transaction.Rollback();

                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        throw new ConflictException("Ya existe un Producto con el mismo Codigo.");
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

        public async Task UpdateProduct(int productId,UpdateProduct updateProduct)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using (var command = new SqlCommand("spUpdateProductPartial", connection, transaction))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        command.Parameters.AddWithValue("@ProductId", productId);

                        
                        command.Parameters.AddWithValue("@Name", (object?)updateProduct.Name ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Description", (object?)updateProduct.Description ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Code", (object?)updateProduct.Code ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Price", (object?)updateProduct.Price ?? DBNull.Value);
                        command.Parameters.AddWithValue("@Img", (object?)updateProduct.Img ?? DBNull.Value);

                        await command.ExecuteNonQueryAsync();

                        transaction.Commit();
                    }
                }
                catch (SqlException ex)
                {
                    transaction.Rollback();
                    
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        throw new ConflictException("Ya existe un producto con el mismo código.");
                    }
                    throw new InternalServerException("Ocurrió un error en la base de datos al actualizar el producto.", ex);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new InternalServerException("Ocurrió un error interno al actualizar el producto.", ex);
                }
            }

        }

        public async Task DeleteProductAsync(int productId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using (var command = new SqlCommand("spDeleteProduct", connection, transaction))
                    {
                        command.CommandType = CommandType.StoredProcedure;
                        command.Parameters.AddWithValue("@ProductId", productId);

                        var rowsAffected = await command.ExecuteNonQueryAsync();

                        if (rowsAffected == 0)
                        {
                           
                            throw new NotFoundException($"El producto con ID {productId} no se encontró.");
                        }

                        transaction.Commit();
                    }
                }
                catch (SqlException ex)
                {
                    transaction.Rollback();
                    
                    if (ex.Number == 50001)
                    {
                        throw new ConflictException("No se puede eliminar el producto porque tiene detalles de factura asociados.");
                    }
                    throw new InternalServerException("Ocurrió un error en la base de datos al eliminar el producto.", ex);
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    throw new InternalServerException("Ocurrió un error interno al eliminar el producto.", ex);
                }
            }
        }
    }
}
