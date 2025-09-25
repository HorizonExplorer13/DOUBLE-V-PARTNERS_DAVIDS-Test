namespace Double_V_Partner_Facturacion.DTOs.Products
{
    public record GetproductsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        /// <summary>
        /// Price per unit
        /// </summary>
        public string Code { get; set; }
        public float? Price { get; set; }
        public string Img { get; set; }
    }
}
