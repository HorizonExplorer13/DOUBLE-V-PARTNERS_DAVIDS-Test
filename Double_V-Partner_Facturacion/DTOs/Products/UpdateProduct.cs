namespace Double_V_Partner_Facturacion.DTOs.Products
{
    public record UpdateProduct
    {
        public string? Name { get; set; }
        public string? Description { get; set; }
        public string? Code { get; set; }
        public float? Price { get; set; }
        public string Img { get; set; }
    }
}
