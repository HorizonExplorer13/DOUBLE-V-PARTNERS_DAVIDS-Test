namespace Double_V_Partner_Facturacion.POCOs
{
    public class Invoice : AuditProps
    {
        public int Id { get; set; }
        public string NumeroFactura { get; set; }
        public int ClientId { get; set; }
        public List<InvoiceDetail> Details { get; set; } = new List<InvoiceDetail>();
        public decimal SubTotal { get; set; }

        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        
    }
}
