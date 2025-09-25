namespace Double_V_Partner_Facturacion.DTOs.Invoice
{
    public record InvoiceDetailDTO
    {
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public string Code { get; set; }
        public decimal PrecioUnitario { get; set; }
        public decimal Total { get { return this.Cantidad * this.PrecioUnitario; } set { } }
    }
}
