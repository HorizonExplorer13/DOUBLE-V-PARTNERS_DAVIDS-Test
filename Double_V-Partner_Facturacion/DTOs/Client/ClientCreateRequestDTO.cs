using System.ComponentModel.DataAnnotations;

namespace Double_V_Partner_Facturacion.DTOs.Client
{
    public record ClientCreateRequestDTO
    {
        [Required(ErrorMessage = "El nombre es requerido.")]
        [StringLength(100, ErrorMessage = "El nombre no puede exceder los 100 caracteres.")]
        public string Name { get; set; }
        [StringLength(100, ErrorMessage = "El apellido no puede exceder los 100 caracteres.")]
        public string? Surname { get; set; }
        [Required(ErrorMessage = "El documento es requerido.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "El documento debe contener 10 dígitos.")]
        public string Doc {  get; set; }

    }
}
