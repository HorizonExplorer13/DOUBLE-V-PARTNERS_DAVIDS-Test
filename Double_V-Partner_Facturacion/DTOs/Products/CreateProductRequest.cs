using System.ComponentModel.DataAnnotations;

namespace Double_V_Partner_Facturacion.DTOs.Products
{
    public record CreateProductRequest
    {
        [Required(ErrorMessage = "El nombre es requerido.")]
        public string Name { get; set; }
        public string? Description { get; set; }
        [Required(ErrorMessage = "Se requeire un codigo de producto")]
        public string Code { get; set; }
        [Required]
        public float? Price { get; set; }
        public string Img { get; set; }
    }
}
