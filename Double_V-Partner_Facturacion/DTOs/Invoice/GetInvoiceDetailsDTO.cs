using Double_V_Partner_Facturacion.DTOs.Products;
using Double_V_Partner_Facturacion.POCOs;

namespace Double_V_Partner_Facturacion.DTOs.Invoice
{
    public record GetInvoiceDetailsDTO : InvoiceDetailDTO
    {
        public int Id { get; set; }

        public int FacturaId { get; set; }
        public GetproductsDTO Product {  get; set; }
        
    }
}
