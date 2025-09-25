using Double_V_Partner_Facturacion.DTOs.Invoice;

namespace Double_V_Partner_Facturacion.IRepositories.Invoice
{
    public interface IInvoiceRepository
    {
        Task CreateInvoiceAsync(CreateInvoiceRequestDTO invoice);
        Task<IEnumerable<GetInvoice>> GetInvoicesAsync();
    }
}
