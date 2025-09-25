using System.ComponentModel.DataAnnotations;

namespace Double_V_Partner_Facturacion.DTOs.Client
{
    public record GetCLientsDTO
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Surname { get; set; }
        public string Doc { get; set; }
    }
}
