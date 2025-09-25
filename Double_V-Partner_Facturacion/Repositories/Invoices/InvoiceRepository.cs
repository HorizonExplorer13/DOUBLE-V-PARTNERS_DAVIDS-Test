using Double_V_Partner_Facturacion.AuxTools.ResultTool;
using Double_V_Partner_Facturacion.DTOs.Client;
using Double_V_Partner_Facturacion.DTOs.Invoice;
using Double_V_Partner_Facturacion.IRepositories.Invoice;
using System.Data;
using System.Data.SqlClient;

namespace Double_V_Partner_Facturacion.Repositories.Invoices
{
    public class InvoiceRepository : IInvoiceRepository
    {
        private readonly string connectionString;

        public InvoiceRepository(string connectionString)
        {
            this.connectionString = connectionString;
        }

        public async Task<IEnumerable<GetInvoice>> GetInvoicesAsync()
        {
            var invoices = new List<GetInvoice>();
            var invoiceDictionary = new Dictionary<int, GetInvoice>();

            using (var connection = new SqlConnection(connectionString))
            {
                using (var command = new SqlCommand("spGetAllInvoices", connection))
                {
                    command.CommandType = CommandType.StoredProcedure;
                    await connection.OpenAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            int invoiceId = reader.GetInt32(reader.GetOrdinal("InvoiceId"));

                            if (!invoiceDictionary.TryGetValue(invoiceId, out var invoice))
                            {
                                invoice = new GetInvoice
                                {
                                    Id = invoiceId,
                                    NumeroFactura = reader.GetString(reader.GetOrdinal("NumeroFactura")),
                                    SubTotal = reader.GetDecimal(reader.GetOrdinal("InvoiceSubTotal")),
                                    Tax = reader.GetDecimal(reader.GetOrdinal("InvoiceTax")),
                                    Total = reader.GetDecimal(reader.GetOrdinal("InvoiceTotal")),
                                    Client = new GetCLientsDTO
                                    {
                                        Id = reader.GetInt32(reader.GetOrdinal("ClientId")),
                                        Name = reader.GetString(reader.GetOrdinal("ClientName")),
                                        Surname = reader.GetString(reader.GetOrdinal("ClientSurname")),
                                        Doc = reader.GetString(reader.GetOrdinal("ClientDoc"))
                                    },
                                    Details = new List<GetInvoiceDetailsDTO>()
                                };
                                invoiceDictionary.Add(invoiceId, invoice);
                                invoices.Add(invoice);
                            }

                            if (reader.IsDBNull(reader.GetOrdinal("DetailId")))
                            {
                                continue;
                            }

                            invoice.Details.Add(new GetInvoiceDetailsDTO
                            {
                                Id = reader.GetInt32(reader.GetOrdinal("DetailId")),
                                FacturaId = invoiceId,
                                Cantidad = reader.GetInt32(reader.GetOrdinal("Cantidad")),
                                PrecioUnitario = reader.GetDecimal(reader.GetOrdinal("PrecioUnitario")),
                                Total = reader.GetDecimal(reader.GetOrdinal("DetailTotal")),
                                Product = new DTOs.Products.GetproductsDTO
                                {
                                    Id = reader.GetInt32(reader.GetOrdinal("ProductId")),
                                    Name = reader.GetString(reader.GetOrdinal("ProductName")),
                                    Code = reader.GetString(reader.GetOrdinal("ProductCode")),
                                    Img = reader.GetString(reader.GetOrdinal("ProductImg"))
                                }
                            });
                        }
                    }
                }
            }
            return invoices;
        }

        public async Task CreateInvoiceAsync(CreateInvoiceRequestDTO invoice)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                await connection.OpenAsync();
                SqlTransaction transaction = connection.BeginTransaction();

                try
                {
                    using (var command = new SqlCommand("spCreateInvoice", connection, transaction))
                    {
                        command.CommandType = CommandType.StoredProcedure;

                        
                        command.Parameters.AddWithValue("@NumeroFactura", invoice.NumeroFactura);
                        command.Parameters.AddWithValue("@ClientId", invoice.ClientId);
                        command.Parameters.AddWithValue("@SubTotal", invoice.SubTotal);
                        command.Parameters.AddWithValue("@Tax", invoice.Tax);
                        command.Parameters.AddWithValue("@Total", invoice.Total);

                       
                        var detailsTable = new DataTable();
                        detailsTable.Columns.Add("ProductoId", typeof(int));
                        detailsTable.Columns.Add("Cantidad", typeof(int));
                        detailsTable.Columns.Add("PrecioUnitario", typeof(decimal));
                        detailsTable.Columns.Add("Total", typeof(decimal));

                        foreach (var detail in invoice.Details)
                        {
                            detailsTable.Rows.Add(detail.ProductoId, detail.Cantidad, detail.PrecioUnitario, detail.Total);
                        }

                        
                        SqlParameter tvpParam = command.Parameters.AddWithValue("@Details", detailsTable);
                        tvpParam.SqlDbType = SqlDbType.Structured;

                        
                        var newInvoiceIdParam = new SqlParameter("@NewInvoiceId", SqlDbType.Int) { Direction = ParameterDirection.Output };
                        command.Parameters.Add(newInvoiceIdParam);

                        
                        await command.ExecuteNonQueryAsync();

                        
                        transaction.Commit();

                        
                        
                    }
                }
                catch (SqlException ex)
                {
                    if (ex.Number == 2627 || ex.Number == 2601)
                    {
                        throw new ConflictException("Ya existe un Producto con ese Codigo.");
                    }

                    throw new InternalServerException("Ocurrió un error en la base de datos.", ex);
                }
                catch (Exception ex)
                {
                    
                    if (transaction != null)
                    {
                        transaction.Rollback();
                    }
                    
                    throw new InternalServerException("Error interno del servidor:",ex);
                }
            }
        }
    }
}
