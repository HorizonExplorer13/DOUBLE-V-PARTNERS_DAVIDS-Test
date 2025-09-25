using System.ComponentModel.DataAnnotations;

namespace Double_V_Partner_Facturacion.DTOs.Client
{
    public record ClientUpdateRequestDTO
    {
        
        [Required]
        public string Name { get; set; }
        [Required]
        public string Surname { get; set; }
    }
}
