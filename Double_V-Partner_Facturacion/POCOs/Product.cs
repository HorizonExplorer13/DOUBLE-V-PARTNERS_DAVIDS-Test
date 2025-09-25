using System.Net.NetworkInformation;

namespace Double_V_Partner_Facturacion.POCOs
{
    public class Product : AuditProps
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Description { get; set; }
        /// <summary>
        /// Price per unit
        /// </summary>
        public int Code { get; set; }
        public float ? Price { get; set; }
        public string Img { get; set; }
    }
}
