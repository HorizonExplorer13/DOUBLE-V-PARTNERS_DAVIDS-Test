using Double_V_Partner_Facturacion.POCOs;
using System.ComponentModel.DataAnnotations;

namespace Double_V_Partner_Facturacion.DTOs.Invoice
{
    public record CreateInvoiceRequestDTO
    {
        [Required(ErrorMessage = "Debe Ingresar un numero de factura")]
        [RegularExpression(@"^\d{4,50}$", ErrorMessage = "El numero de factura debe contener almenos 4 dígitos y maximo 50.")]
        public string NumeroFactura { get; set; }
        public int ClientId { get; set; }
        public List<InvoiceDetailDTO> Details { get; set; } = new List<InvoiceDetailDTO>();
        public decimal SubTotal { get {
                return Details?.Sum(d => d.Total) ?? 0;
            } set { } }

        public decimal Tax { get {
                return this.SubTotal * 19 / 100;
            } set { } }
        public decimal Total { get { return this.SubTotal + this.Tax; } set { } }
    }
}
