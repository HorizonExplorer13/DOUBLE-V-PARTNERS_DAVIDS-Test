using Double_V_Partner_Facturacion.DTOs.Client;

namespace Double_V_Partner_Facturacion.DTOs.Invoice
{
    public record GetInvoice : CreateInvoiceRequestDTO
    {
        public int Id { get; set; }
        
        public GetCLientsDTO Client {  get; set; }

        public List<GetInvoiceDetailsDTO> Details { get; set; }
    }
}
